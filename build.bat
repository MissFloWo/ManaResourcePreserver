@echo off
setlocal
set "SCRIPT_DIR=%~dp0"
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%SCRIPT_DIR%build.ps1" %*
if errorlevel 1 (
  echo Build failed. See the error above.
  exit /b 1
)
exit /b 0

