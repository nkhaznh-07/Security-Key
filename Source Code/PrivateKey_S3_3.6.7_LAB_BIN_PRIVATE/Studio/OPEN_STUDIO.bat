@echo off
setlocal
cd /d "%~dp0"
if not exist PrivateKeyStudio_3.2.4.exe (
 call BUILD_AND_OPEN.bat
 exit /b
)
start "" "%~dp0PrivateKeyStudio_3.2.4.exe"
