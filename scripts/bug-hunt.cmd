@echo off
setlocal
cd /d "%~dp0.."
where dotnet >nul 2>nul
if errorlevel 1 (
  set "DOTNET_BIN=%USERPROFILE%\.dotnet\dotnet.exe"
) else (
  set "DOTNET_BIN=dotnet"
)
"%DOTNET_BIN%" run --project "tools\BugHunt\BugHunt.csproj" -c Release -- %*
