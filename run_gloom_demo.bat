@echo off
setlocal
cd /d "%~dp0"
dotnet build Cthangover.csproj --nologo -v:q
if errorlevel 1 exit /b 1
if "%GODOT_BIN%"=="" set GODOT_BIN=godot.exe
call "%~dp0run_godot.bat" -- --game=gloom_demo --new --itest=gloom_demo
set GLOOM_DEMO_EXIT=%ERRORLEVEL%
pause
exit /b %GLOOM_DEMO_EXIT%
