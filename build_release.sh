#!/usr/bin/env bash
# ---------------------------------------------------------------------------
# Build release packages from the export presets in export_presets.cfg.
# Windows twin: build_release.bat.
#
# Usage:
#   ./build_release.sh                 both platforms
#   ./build_release.sh linux           only Linux
#   ./build_release.sh windows         only Windows
#   ./build_release.sh --no-archive    folders only, no .tar.gz/.zip
#   ./build_release.sh --verify        after the build, play the Linux release
#                                      up to the prologue (needs a display or
#                                      xvfb-run)
#
# Output: releases/<platform>/ (ready-to-run game dir) and
#         releases/cthangover-<version>-<platform>.{tar.gz,zip}
#
# The pck carries only engine resources; mods/, collections/ and config/ are
# copied loose next to the executable, because the runtime mod pipeline reads
# them from the game dir. Dev-only parts of the mods (git repos, GUI test
# suites, native sources, debug symbols, the other platform's natives) are
# left out. Fixture mods named test_* are excluded; stat_checks is gameplay.
#
# --verify unpacks the release into a temp dir, adds the menu_base GUI test
# suites and runs `--frontend --itest=new_game` from another working dir with
# the NuGet cache hidden (like a player's machine): menu -> Play -> cthangover
# -> New game -> prolog_alley with Marao's dialog. Exit code 1 when it fails.
#
# Needs Godot 4.6.3 mono ($GODOT_BIN or `godot` on PATH, see
# /workspace/tools/env.sh) with the 4.6.3.stable.mono export templates and Go
# ($GO_BIN, the workspace toolchain, or `go` on PATH) for the launcher.
# ---------------------------------------------------------------------------
set -euo pipefail

cd "$(dirname "$0")"

GODOT="${GODOT_BIN:-godot}"
workspace_go="../tools/go/linux-amd64/1.26.10/go/bin/go"
if [ -z "${GO_BIN:-}" ] && [ -x "$workspace_go" ]; then
    GO_BIN="$workspace_go"
fi
GO="${GO_BIN:-go}"
VERSION="$(sed -n 's/^config\/version="\(.*\)"/\1/p' project.godot)"
VERIFY_TIMEOUT=900
ARCHIVE=1
VERIFY=0
PLATFORMS=()
for arg in "$@"; do
    case "$arg" in
        linux|windows) PLATFORMS+=("$arg") ;;
        --no-archive)  ARCHIVE=0 ;;
        --verify)      VERIFY=1 ;;
        *) echo "unknown argument: $arg" >&2; exit 2 ;;
    esac
done
[ ${#PLATFORMS[@]} -eq 0 ] && PLATFORMS=(windows linux)

dotnet build mods/debug_client/source_code/DebugClient.Mcp.csproj -c Release -p:RestoreLockedMode=true --nologo

# Without it Godot scans earlier builds as project files and packs them.
mkdir -p releases
touch releases/.gdignore

# Copy a loose content tree into the release, dropping dev-only files.
copy_tree() {
    local src="$1" dst="$2"; shift 2
    mkdir -p "$dst"
    tar -C "$src" -cf - \
        --exclude='.git' --exclude='.git-template' --exclude='test_suites' \
        --exclude='source_code' --exclude='*.pdb' --exclude='*.lib' \
        --exclude='./*.zip' "$@" . \
        | tar -C "$dst" -xf -
}

build() {
    local platform="$1" preset exe engine goos natives_skip
    case "$platform" in
        windows) preset="Windows Desktop"; exe="cthangover.exe";     engine="cthangover-engine.exe";     goos=windows; natives_skip='*.so' ;;
        linux)   preset="Linux";           exe="cthangover.x86_64"; engine="cthangover-engine.x86_64"; goos=linux;   natives_skip='native/*.dll' ;;
    esac
    local out="releases/$platform"

    echo "=== $platform: export ($preset) ==="
    mkdir -p "$out"
    # Rebuilding an unpacked release must preserve its portable user data.
    find "$out" -mindepth 1 -maxdepth 1 ! -name data -exec rm -rf -- {} +
    "$GODOT" --headless --path . --export-release "$preset" "$out/$engine"
    [ -f "$out/$engine" ] || { echo "export of $platform produced no $engine" >&2; exit 1; }

    local launcher_flags=()
    if [ "$platform" = windows ]; then
        launcher_flags=(-ldflags=-H=windowsgui)
    fi
    GOOS="$goos" GOARCH=amd64 CGO_ENABLED=0 "$GO" -C tools/portable-launcher build \
        "${launcher_flags[@]}" -o "$PWD/$out/$exe" .
    if [ "$platform" = linux ]; then
        chmod +x "$out/$exe" "$out/$engine"
    fi

    local rid=linux-x64
    [ "$platform" != windows ] || rid=win-x64

    echo "=== $platform: loose content ==="
    # test_* is reserved for fixture mods; stat_checks is runtime gameplay.
    copy_tree mods        "$out/mods" --exclude='./test_*' --exclude="$natives_skip"
    copy_tree collections "$out/collections"
    copy_tree config      "$out/config"
    copy_tree DebugClient "$out/DebugClient" --exclude='__pycache__'
    "${PYTHON_BIN:-python3}" tests/verify_release_runtime.py "$out" "$rid"
    if [ "$platform" = windows ] && [ "$(uname -s)" = Linux ]; then
        win_path="$(command -v wslpath)" || { echo "Windows assembly preparation needs the native Windows launcher; run build_release.bat windows on Windows." >&2; exit 1; }
        "${WINDOWS_PYTHON_BIN:-python.exe}" "$("$win_path" -w "$PWD/tools/prebuild_mod_assemblies.py")" \
            "$("$win_path" -w "$PWD/$out")" "$rid"
    else
        "${PYTHON_BIN:-python3}" tools/prebuild_mod_assemblies.py "$out" "$rid"
    fi

    if [ "$ARCHIVE" -eq 1 ]; then
        local name="cthangover-$VERSION-$platform"
        if [ "$platform" = linux ]; then
            tar -C releases -czf "releases/$name.tar.gz" --exclude=linux/data --transform "s|^linux|$name|" linux
            echo "archive: releases/$name.tar.gz"
        elif command -v zip >/dev/null; then
            # The archive root is named through a symlink in a temp dir:
            # releases/<name> may be the user's own unpacked copy.
            local tmp
            tmp="$(mktemp -d)"
            ln -s "$PWD/releases/windows" "$tmp/$name"
            rm -f "releases/$name.zip"
            (cd "$tmp" && zip -qr "$OLDPWD/releases/$name.zip" "$name" -x "$name/data" "$name/data/*")
            rm -rf "$tmp"
            echo "archive: releases/$name.zip"
        else
            echo "zip not found: releases/windows left as a folder"
        fi
    fi
}

# Plays the Linux release like a player up to the prologue (see header).
verify_linux() {
    echo "=== linux: verify (menu -> New game -> prologue) ==="
    local dir game log status
    dir="$(mktemp -d)"
    # EXIT also covers verifier/display failures; signals terminate through the same cleanup.
    trap "cleanup_verify_linux $(printf '%q' "$dir")" EXIT
    trap 'exit 130' INT
    trap 'exit 143' TERM
    game="$dir/game"
    mkdir -p "$game"
    # --no-archive must never select a leftover archive from an earlier build.
    if [ "$ARCHIVE" -eq 1 ]; then
        echo "verify source: archive created by this build"
        tar -xzf "releases/cthangover-$VERSION-linux.tar.gz" -C "$game" --strip-components=1
    else
        echo "verify source: freshly exported releases/linux folder"
        tar -C releases/linux --exclude=./data -cf - . | tar -C "$game" -xf -
    fi
    "${PYTHON_BIN:-python3}" tests/verify_release_runtime.py "$game" linux-x64 --expected-release releases/linux
    cp -r mods/menu_base/test_suites "$game/mods/menu_base/"

    log="$game/data/cthangover/logs/cthangover.log"

    local runner=()
    if [ -z "${DISPLAY:-}" ] && [ -z "${WAYLAND_DISPLAY:-}" ]; then
        command -v xvfb-run >/dev/null || { echo "no display and no xvfb-run: cannot verify" >&2; exit 1; }
        runner=(xvfb-run -a -s "-screen 0 1920x1080x24")
    fi

    set +e
    (cd "$dir" && unset CTHANGOVER_DATA_HOME && NUGET_PACKAGES="$dir/no_nuget" timeout "$VERIFY_TIMEOUT" \
        "${runner[@]}" "$game/cthangover.x86_64" -- --frontend --itest=new_game > "$dir/stdout.log" 2>&1)
    status=$?
    set -e

    local result
    result="$(grep -a '\[TEST_RESULT\] name=new_game' "$log" 2>/dev/null | tail -1 || true)"
    grep -a 'NewGameTest: \[FAIL\]' "$log" 2>/dev/null || true
    if [ "$status" -eq 0 ] && [[ "$result" == *"failed=0"* ]]; then
        echo "verify: OK — ${result#*\] }"
        rm -rf "$dir"
        trap - EXIT INT TERM
    else
        echo "verify: FAILED (exit $status) ${result:-no [TEST_RESULT] line}" >&2
        echo "game log: $log, stdout: $dir/stdout.log" >&2
        exit 1
    fi
}

cleanup_verify_linux() {
    # EXIT can run after verify_linux's local variables have left scope.
    local cleanup_dir="$1"
    if [ -d "$cleanup_dir" ]; then
        mkdir -p releases/verify-logs || true
        cp "$cleanup_dir/stdout.log" releases/verify-logs/linux-stdout.log 2>/dev/null || true
        rm -rf "$cleanup_dir"
    fi
}

for p in "${PLATFORMS[@]}"; do build "$p"; done
echo "done: ${PLATFORMS[*]} (version $VERSION)"

if [ "$VERIFY" -eq 1 ]; then
    if [[ " ${PLATFORMS[*]} " == *" linux "* ]]; then
        verify_linux
    else
        echo "verify: the Windows release is verified by build_release.bat --verify on Windows"
    fi
fi
