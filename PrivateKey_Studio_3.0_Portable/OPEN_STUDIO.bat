@echo off
setlocal
cd /d "%~dp0"
if not exist PrivateKeyStudio.exe (
 call BUILD_AND_OPEN.bat
 exit /b
)
start "" "%~dp0PrivateKeyStudio.exe"
