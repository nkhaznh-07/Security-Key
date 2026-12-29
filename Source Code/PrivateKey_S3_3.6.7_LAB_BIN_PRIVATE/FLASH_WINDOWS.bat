@echo off
setlocal
cd /d "%~dp0"
where py >nul 2>nul
if %errorlevel%==0 (
    set "PYTHON=py -3"
) else (
    set "PYTHON=python"
)
%PYTHON% --version
if errorlevel 1 goto :missing
set "VENV=%LOCALAPPDATA%\PrivateKeyS3\esptool4"
if not exist "%VENV%\Scripts\python.exe" (
    %PYTHON% -m venv "%VENV%"
    if errorlevel 1 goto :failed
)
"%VENV%\Scripts\python.exe" -c "import serial, esptool; assert esptool.__version__.startswith('4.')" >nul 2>nul
if errorlevel 1 "%VENV%\Scripts\python.exe" -m pip install "esptool>=4.9,<5" pyserial
if errorlevel 1 goto :failed
"%VENV%\Scripts\python.exe" flash_windows.py
if errorlevel 1 goto :failed
echo.
pause
exit /b 0
:missing
echo Can Python 3.9 tro len: https://www.python.org/downloads/windows/
:failed
echo Khong hoan tat. Doc thong bao loi o tren.
pause
exit /b 1
