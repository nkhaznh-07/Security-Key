@echo off
setlocal
pushd "%~dp0" || exit /b 1
set "CSC=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" (
 echo .NET Framework 4.8 compiler not found.
 goto fail
)
"%CSC%" /nologo /target:winexe /platform:anycpu /optimize+ /codepage:65001 /win32icon:Web\logo.ico /win32manifest:Studio.manifest /out:PrivateKeyStudio_4.0.0.new.exe /reference:System.dll /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Web.Extensions.dll /resource:Web\device.js,ui.device.js /resource:Web\display.js,ui.display.js /resource:Web\fonts.css,ui.fonts.css /resource:Web\icons.js,ui.icons.js /resource:Web\index.html,ui.index.html /resource:Web\live.js,ui.live.js /resource:Web\logo.ico,ui.logo.ico /resource:Web\model.js,ui.model.js /resource:Web\pages.js,ui.pages.js /resource:Web\style.css,ui.style.css /resource:Web\ui.js,ui.ui.js Host.cs Wired.cs AssemblyInfo.cs
if errorlevel 1 goto fail
move /y PrivateKeyStudio_4.0.0.new.exe PrivateKeyStudio_4.0.0.exe >nul
if errorlevel 1 goto fail
start "" "%CD%\PrivateKeyStudio_4.0.0.exe"
popd
exit /b 0
:fail
echo Close Studio and check the error above. Use a writable folder.
popd
pause
exit /b 1
