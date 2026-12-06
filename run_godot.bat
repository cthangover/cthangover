@echo off
rem Launch Godot with project-local saves, logs, and renderer caches.
setlocal
if "%GODOT_BIN%"=="" set GODOT_BIN=godot
if not defined CTHANGOVER_DATA_HOME (
    set "CTHANGOVER_DATA_HOME=%~dp0data"
    if not exist "%~dp0data\." (
        mkdir "%~dp0data"
        if errorlevel 1 exit /b 1
    )
    if not exist "%~dp0data\.gdignore" (
        type nul > "%~dp0data\.gdignore"
        if errorlevel 1 exit /b 1
    )
)
if not "%CTHANGOVER_DATA_HOME:~1,2%"==":\" if not "%CTHANGOVER_DATA_HOME:~0,2%"=="\\" (
    echo CTHANGOVER_DATA_HOME must be absolute. >&2
    exit /b 1
)
set "APPDATA=%CTHANGOVER_DATA_HOME%"
set "LOCALAPPDATA=%CTHANGOVER_DATA_HOME%\cthangover\os_cache"
if not exist "%LOCALAPPDATA%\." (
    mkdir "%LOCALAPPDATA%"
    if errorlevel 1 exit /b 1
)
"%GODOT_BIN%" --path "%~dp0." %*
exit /b %ERRORLEVEL%
