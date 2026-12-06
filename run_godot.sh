#!/usr/bin/env bash
# Launch Godot with project-local saves, logs, and renderer caches.
set -euo pipefail
project="$(cd "$(dirname "$0")" && pwd)"
if [[ -z "${CTHANGOVER_DATA_HOME:-}" ]]; then
    CTHANGOVER_DATA_HOME="$project/data"
    mkdir -p "$CTHANGOVER_DATA_HOME"
    touch "$CTHANGOVER_DATA_HOME/.gdignore"
fi
export CTHANGOVER_DATA_HOME
if [[ "$CTHANGOVER_DATA_HOME" != /* ]]; then
    echo "CTHANGOVER_DATA_HOME must be absolute: $CTHANGOVER_DATA_HOME" >&2
    exit 1
fi
export XDG_DATA_HOME="$CTHANGOVER_DATA_HOME"
export XDG_CACHE_HOME="$CTHANGOVER_DATA_HOME/cthangover/os_cache"
mkdir -p "$XDG_CACHE_HOME"
exec "${GODOT_BIN:-godot}" --path "$project" "$@"
