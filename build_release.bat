@echo off
rem ---------------------------------------------------------------------------
rem Build release packages from the export presets in export_presets.cfg.
rem Linux/WSL twin: build_release.sh (same layout, same checks).
rem
rem Usage:
rem   build_release.bat                  both platforms
rem   build_release.bat windows          only Windows
rem   build_release.bat linux            only Linux
rem   build_release.bat --no-archive     folders only, no .zip/.tar.gz
rem   build_release.bat --verify         after the build, play the Windows
rem                                      release up to the prologue
rem
rem Output: releases\<platform>\ (ready-to-run game dir) and
rem         releases\cthangover-<version>-<platform>.zip / .tar.gz
rem
rem The pck carries only engine resources; mods\, collections\ and config\ are
rem copied loose next to the executable (the runtime mod pipeline reads them
rem from the game dir). Dev-only parts of the mods (git repos, GUI test suites,
rem native sources, debug symbols, the other platform's natives) are left out.
rem test_* fixture mods are excluded; stat_checks is runtime gameplay.
rem
rem The Linux .tar.gz is packed through WSL when it is available, so the
rem executable keeps its +x bit; Windows tar.exe cannot store it, then the
rem player has to run `chmod +x cthangover{,-engine}.x86_64` once.
rem
rem --verify unpacks the Windows release into %%TEMP%%, adds the menu_base GUI
rem test suites and runs `--frontend --itest=new_game` from another working
rem dir with the NuGet cache hidden (like a player's machine): menu - Play -
rem cthangover - New game - prolog_alley with Marao's dialog. A window opens
rem and the test drives it on its own; do not click into it.
rem
rem Needs Godot 4.6.3 mono (%%GODOT_BIN%% or godot on PATH) with the
rem 4.6.3.stable.mono export templates, Windows 10+ (tar.exe, robocopy),
rem and Go (%%GO_BIN%%, the workspace toolchain, or go on PATH).
rem ---------------------------------------------------------------------------

chcp 65001 >nul
setlocal EnableExtensions
if "%PYTHON_BIN%"=="" set PYTHON_BIN=python

if "%GODOT_BIN%"=="" set GODOT_BIN=godot
set "WORKSPACE_GO=%~dp0..\tools\go\windows-amd64\1.26.10\go\bin\go.exe"
if not defined GO_BIN if exist "%WORKSPACE_GO%" set "GO_BIN=%WORKSPACE_GO%"
if not defined GO_BIN set "GO_BIN=go"

set DO_WINDOWS=0
set DO_LINUX=0
set ARCHIVE=1
set VERIFY=0

:parse
if "%~1"=="" goto :parsed
if /i "%~1"=="windows"      (set DO_WINDOWS=1& shift & goto :parse)
if /i "%~1"=="linux"        (set DO_LINUX=1& shift & goto :parse)
if /i "%~1"=="--no-archive" (set ARCHIVE=0& shift & goto :parse)
if /i "%~1"=="--verify"     (set VERIFY=1& shift & goto :parse)
echo Unknown argument: %~1
exit /b 2

:parsed
if "%DO_WINDOWS%%DO_LINUX%"=="00" (set DO_WINDOWS=1& set DO_LINUX=1)

pushd "%~dp0"

for /f "tokens=2 delims==" %%v in ('findstr /b /c:"config/version=" project.godot') do set VERSION=%%~v
if "%VERSION%"=="" (
    echo Cannot read config/version from project.godot.
    goto :fail
)

dotnet build mods\debug_client\source_code\DebugClient.Mcp.csproj -c Release -p:RestoreLockedMode=true --nologo
if errorlevel 1 goto :fail

rem Without it Godot scans earlier builds as project files and packs them.
if not exist releases mkdir releases
type nul > releases\.gdignore

if "%DO_WINDOWS%"=="1" (
    call :build windows "Windows Desktop" cthangover.exe cthangover-engine.exe
    if errorlevel 1 goto :fail
)
if "%DO_LINUX%"=="1" (
    call :build linux "Linux" cthangover.x86_64 cthangover-engine.x86_64
    if errorlevel 1 goto :fail
)
echo done: version %VERSION%

if "%VERIFY%"=="1" (
    if "%DO_WINDOWS%"=="1" (
        call :verify
        if errorlevel 1 goto :fail
    ) else (
        echo verify: the Linux release is verified by build_release.sh --verify on Linux
    )
)

popd
echo.
echo Release build finished.
exit /b 0

:fail
popd
echo.
echo Release build FAILED - see the output above.
exit /b 1


rem ---------------------------------------------------------------------------
rem :build <platform> <preset> <launcher> <engine>
rem ---------------------------------------------------------------------------
:build
set PLATFORM=%~1
set PRESET=%~2
set EXE=%~3
set ENGINE=%~4
set OUT=releases\%PLATFORM%
set NAME=cthangover-%VERSION%-%PLATFORM%

echo === %PLATFORM%: export (%PRESET%) ===
if not exist "%OUT%" mkdir "%OUT%"
rem Rebuilding an unpacked release must preserve its portable user data.
for /d %%d in ("%OUT%\*") do if /i not "%%~nxd"=="data" (
    rmdir /s /q "%%~fd"
    if exist "%%~fd" exit /b 1
)
for %%f in ("%OUT%\*") do if exist "%%~ff" if not exist "%%~ff\" if /i not "%%~nxf"=="data" (
    del /f /q "%%~ff"
    if exist "%%~ff" exit /b 1
)
"%GODOT_BIN%" --headless --path . --export-release "%PRESET%" "%OUT%\%ENGINE%"
if errorlevel 1 exit /b 1
if not exist "%OUT%\%ENGINE%" (
    echo Export of %PLATFORM% produced no %ENGINE%.
    exit /b 1
)
call :build_launcher
if errorlevel 1 exit /b 1

set RID=linux-x64
if "%PLATFORM%"=="windows" set RID=win-x64

echo === %PLATFORM%: loose content ===
if "%PLATFORM%"=="windows" (set NATIVE_SKIP=*.so) else (set NATIVE_SKIP=)
rem test_* is reserved for fixture mods; stat_checks is runtime gameplay.
call :copy_tree mods "%OUT%\mods" %NATIVE_SKIP%
if errorlevel 1 exit /b 1
call :copy_tree collections "%OUT%\collections"
if errorlevel 1 exit /b 1
call :copy_tree config "%OUT%\config"
if errorlevel 1 exit /b 1
call :copy_tree DebugClient "%OUT%\DebugClient"
if errorlevel 1 exit /b 1
if "%PLATFORM%"=="linux" (
    for /d %%m in ("%OUT%\mods\*") do if exist "%%m\native\*.dll" del /q "%%m\native\*.dll"
)

"%PYTHON_BIN%" tests\verify_release_runtime.py "%OUT%" "%RID%"
if errorlevel 1 exit /b 1
if "%PLATFORM%"=="windows" (
    "%PYTHON_BIN%" tools\prebuild_mod_assemblies.py "%OUT%" "%RID%"
) else (
    wsl --cd "%CD%" python3 tools/prebuild_mod_assemblies.py releases/linux "%RID%"
)
if errorlevel 1 exit /b 1

if "%ARCHIVE%"=="0" exit /b 0
if "%PLATFORM%"=="windows" (
    if exist "releases\%NAME%.zip" del /q "releases\%NAME%.zip"
    call :pack_windows
    if errorlevel 1 exit /b 1
    echo archive: releases\%NAME%.zip
    exit /b 0
)
call :pack_linux
exit /b %ERRORLEVEL%


rem ---------------------------------------------------------------------------
rem :build_launcher — build the public executable for the export's platform.
:build_launcher
setlocal
set "GOOS=%PLATFORM%"
set "GOARCH=amd64"
set "CGO_ENABLED=0"
set "LAUNCHER_FLAGS="
if "%PLATFORM%"=="windows" set "LAUNCHER_FLAGS=-ldflags=-H=windowsgui"
"%GO_BIN%" -C tools\portable-launcher build %LAUNCHER_FLAGS% -o "%CD%\%OUT%\%EXE%" .
exit /b %ERRORLEVEL%


rem ---------------------------------------------------------------------------
rem :copy_tree <src> <dst> [extra file masks to skip]
rem robocopy exit codes below 8 mean success.
rem ---------------------------------------------------------------------------
:copy_tree
set FIXTURE_SKIP=
if /i "%~1"=="mods" set FIXTURE_SKIP=test_*
robocopy "%~1" "%~2" /E /XJ /XD .git .git-template test_suites source_code __pycache__ %FIXTURE_SKIP% /XF *.pdb *.lib *.zip %3 /NFL /NDL /NJH /NJS /NP >nul
if errorlevel 8 (
    echo Copying %~1 failed.
    exit /b 1
)
exit /b 0


rem ---------------------------------------------------------------------------
rem :pack_windows — releases\<NAME>.zip.
rem Windows tar.exe has no GNU --transform, so stage the archive root name.
rem ---------------------------------------------------------------------------
:pack_windows
call :pack_staged zip
exit /b %ERRORLEVEL%


rem ---------------------------------------------------------------------------
rem :pack_linux — releases\<NAME>.tar.gz, through WSL when possible.
rem ---------------------------------------------------------------------------
:pack_linux
if exist "releases\%NAME%.tar.gz" del /q "releases\%NAME%.tar.gz"
set WSL_RELEASES=
set RELEASES_FWD=%CD:\=/%
where wsl >nul 2>nul
if not errorlevel 1 (
    for /f "delims=" %%p in ('wsl wslpath -a "%RELEASES_FWD%/releases" 2^>nul') do set WSL_RELEASES=%%p
)
if not "%WSL_RELEASES%"=="" (
    wsl chmod +x "%WSL_RELEASES%/linux/cthangover.x86_64" "%WSL_RELEASES%/linux/cthangover-engine.x86_64"
    if errorlevel 1 exit /b 1
    wsl tar -C "%WSL_RELEASES%" -czf "%WSL_RELEASES%/%NAME%.tar.gz" --exclude="linux/[dD][aA][tT][aA]" --transform "s|^linux|%NAME%|" linux
    if errorlevel 1 exit /b 1
    echo archive: releases\%NAME%.tar.gz
    exit /b 0
)
call :pack_staged tar.gz
if errorlevel 1 exit /b 1
echo archive: releases\%NAME%.tar.gz
echo WARNING: packed without WSL - after unpacking run: chmod +x cthangover.x86_64 cthangover-engine.x86_64
exit /b 0


rem ---------------------------------------------------------------------------
rem :pack_staged <extension> — archive with an isolated top-level directory.
rem ---------------------------------------------------------------------------
:pack_staged
setlocal
set "PACK_ROOT=releases\.pack-%RANDOM%-%RANDOM%"
mkdir "%PACK_ROOT%"
if errorlevel 1 exit /b 1
move "%OUT%" "%PACK_ROOT%\%NAME%" >nul
if errorlevel 1 (
    rmdir "%PACK_ROOT%"
    exit /b 1
)
tar -a -c -f "releases\%NAME%.%~1" --exclude "%NAME%/[dD][aA][tT][aA]" -C "%PACK_ROOT%" "%NAME%"
set "PACK_ERR=%ERRORLEVEL%"
if exist "%OUT%" (
    echo Cannot restore the release folder because "%OUT%" was recreated. It is still in "%PACK_ROOT%\%NAME%".
    exit /b 1
)
move "%PACK_ROOT%\%NAME%" "%OUT%" >nul
if errorlevel 1 (
    echo Cannot restore the release folder. It is still in "%PACK_ROOT%\%NAME%".
    exit /b 1
)
rmdir "%PACK_ROOT%"
if not "%PACK_ERR%"=="0" echo Packing releases\%NAME%.%~1 failed.
exit /b %PACK_ERR%


rem ---------------------------------------------------------------------------
rem :verify — plays the Windows release up to the prologue (see header).
rem ---------------------------------------------------------------------------
:verify
echo === windows: verify (menu - New game - prologue) ===
set VDIR=%TEMP%\cthangover_verify_%RANDOM%%RANDOM%
set VGAME=%VDIR%\game
mkdir "%VGAME%"
rem --no-archive must never select an old ZIP left by an earlier build.
if "%ARCHIVE%"=="1" (
    echo verify source: archive created by this build
    tar -x -f "releases\cthangover-%VERSION%-windows.zip" -C "%VGAME%" --strip-components 1
    if errorlevel 1 exit /b 1
) else (
    echo verify source: freshly exported releases\windows folder
    robocopy releases\windows "%VGAME%" /E /XD "%CD%\releases\windows\data" /NFL /NDL /NJH /NJS /NP >nul
    if errorlevel 8 exit /b 1
)
"%PYTHON_BIN%" tests\verify_release_runtime.py "%VGAME%" win-x64 --expected-release releases\windows
if errorlevel 1 exit /b 1
robocopy mods\menu_base\test_suites "%VGAME%\mods\menu_base\test_suites" /E /NFL /NDL /NJH /NJS /NP >nul
if not exist "%VGAME%\cthangover.exe" (
    echo verify: the unpacked release has no cthangover.exe
    exit /b 1
)

set "VLOG=%VGAME%\data\cthangover\logs\cthangover.log"

pushd "%VDIR%"
set NUGET_PACKAGES=%VDIR%\no_nuget
set "CTHANGOVER_DATA_HOME="
start "" /wait "%VGAME%\cthangover.exe" -- --frontend --itest=new_game
set VEXIT=%ERRORLEVEL%
set NUGET_PACKAGES=
popd

set VRESULT=
if exist "%VLOG%" (
    for /f "delims=" %%l in ('findstr /l /c:"name=new_game passed=" "%VLOG%"') do set VRESULT=%%l
    findstr /l /c:"NewGameTest: [FAIL]" "%VLOG%"
)

echo %VRESULT% | findstr /l /c:"failed=0" >nul
if "%VEXIT%"=="0" if not errorlevel 1 (
    echo verify: OK - %VRESULT%
    rmdir /s /q "%VDIR%"
    exit /b 0
)
echo verify: FAILED (exit %VEXIT%) %VRESULT%
echo game log: %VLOG%
echo unpacked release kept in: %VDIR%
exit /b 1
