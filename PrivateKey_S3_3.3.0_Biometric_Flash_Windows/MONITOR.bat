@echo off
cd /d "%~dp0"
set "VENV=%LOCALAPPDATA%\PrivateKeyS3\esptool4"
if not exist "%VENV%\Scripts\python.exe" set "VENV=.venv"
"%VENV%\Scripts\python.exe" monitor.py
pause
