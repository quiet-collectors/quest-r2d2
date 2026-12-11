@echo off
setlocal
set "PYTHONIOENCODING=utf-8"
chcp 65001 >nul
pushd "%~dp0"
where python.exe >nul 2>nul
if errorlevel 1 goto no_python
python.exe -X utf8 -u "%~dp0run_offline.py" %*
set "test_exit=%errorlevel%"
goto finish
:no_python
echo Python 3 x64 was not found on PATH. The game has not been started.
set "test_exit=1"
:finish
if /i "%~1"=="--dry-run" goto done
echo.
pause
:done
popd
exit /b %test_exit%
