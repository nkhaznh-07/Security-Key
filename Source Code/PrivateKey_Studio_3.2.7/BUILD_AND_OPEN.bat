@echo off
rem PrivateKey S3 integrations and customizations © 2026 Nguyễn Duy Khánh. Original licenses retained.
setlocal
cd /d "%~dp0"
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" (
 echo Missing .NET Framework compiler. See README_VI.txt.
 pause
 exit /b 1
)
"%CSC%" /nologo /target:winexe /platform:anycpu /optimize+ /codepage:65001 /win32icon:PrivateKey.ico /win32manifest:Studio.manifest /out:PrivateKeyStudio_3.2.7.new.exe /reference:System.dll /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Web.Extensions.dll /reference:System.Management.dll Studio.cs Wired.cs ModernUI.cs AssemblyInfo.cs
if errorlevel 1 (
 echo Build failed. Copy the error above.
 pause
 exit /b 1
)
move /y "PrivateKeyStudio_3.2.7.new.exe" "PrivateKeyStudio_3.2.7.exe" >nul
if errorlevel 1 (
 echo Close PrivateKeyStudio_3.2.7.exe before rebuilding.
 pause
 exit /b 1
)
start "" "%~dp0PrivateKeyStudio_3.2.7.exe"
