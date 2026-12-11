@echo off
setlocal
set "questPlayer=%~1"
if not defined questPlayer if exist "%~dp0..\QuestForR2D2.exe" set "questPlayer=%~dp0..\QuestForR2D2.exe"
if not defined questPlayer if exist "%~dp0QuestForR2D2.exe" set "questPlayer=%~dp0QuestForR2D2.exe"
if not defined questPlayer (
  echo Drag QuestForR2D2.exe onto Start.cmd.
  pause
  exit /b 1
)
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0Run-Standalone.ps1" -Player "%questPlayer%"
set "questStatus=%ERRORLEVEL%"
pause
exit /b %questStatus%
