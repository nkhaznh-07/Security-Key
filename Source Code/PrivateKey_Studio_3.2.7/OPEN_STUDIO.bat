@echo off
rem PrivateKey S3 integrations and customizations © 2026 Nguyễn Duy Khánh. Original licenses retained.
setlocal
cd /d "%~dp0"
if not exist PrivateKeyStudio_3.2.7.exe (
 call BUILD_AND_OPEN.bat
 exit /b
)
start "" "%~dp0PrivateKeyStudio_3.2.7.exe"
