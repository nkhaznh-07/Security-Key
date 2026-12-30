@echo off
setlocal EnableExtensions DisableDelayedExpansion
pushd "%~dp0" || exit /b 1
set "CSC=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" (
 echo Windows x64 with .NET Framework 4.8 is required.
 goto fail
)
set "VER=1.0.2903.40"
set "PKG=Microsoft.Web.WebView2.%VER%.nupkg"
if exist "%PKG%" goto extract
echo [1/3] Downloading Microsoft WebView2 SDK from NuGet...
"%SystemRoot%\System32\curl.exe" --fail --location --proto "=https" --proto-redir "=https" --retry 2 --connect-timeout 25 --max-time 180 -o "%PKG%.part" "https://api.nuget.org/v3-flatcontainer/microsoft.web.webview2/%VER%/microsoft.web.webview2.%VER%.nupkg"
if errorlevel 1 goto fail
move /y "%PKG%.part" "%PKG%" >nul || goto fail
:extract
echo [2/3] Preparing Windows x64 dependencies...
set "SDK=SDK-%RANDOM%-%RANDOM%"
mkdir "%SDK%" || goto fail
"%SystemRoot%\System32\tar.exe" -xf "%PKG%" -C "%SDK%"
if errorlevel 1 goto fail
set "LIB=%SDK%\lib\net462"
if not exist "%LIB%\Microsoft.Web.WebView2.WinForms.dll" set "LIB=%SDK%\lib\net45"
if not exist Desktop mkdir Desktop
copy /y "%LIB%\Microsoft.Web.WebView2.Core.dll" "Desktop\" >nul || goto fail
copy /y "%LIB%\Microsoft.Web.WebView2.WinForms.dll" "Desktop\" >nul || goto fail
copy /y "%SDK%\runtimes\win-x64\native\WebView2Loader.dll" "Desktop\" >nul || goto fail
copy /y "Web\LICENSE-*.txt" "Desktop\" >nul
copy /y "%SDK%\LICENSE*" "Desktop\" >nul
copy /y "%SDK%\*NOTICE*" "Desktop\" >nul
copy /y "README_VI.md" "Desktop\" >nul
echo [3/3] Building PrivateKey Studio Desktop...
"%CSC%" /nologo /target:winexe /platform:x64 /optimize+ /codepage:65001 /win32icon:Web\logo.ico /win32manifest:Studio.manifest /out:Desktop\PrivateKeyStudio.exe /reference:Desktop\Microsoft.Web.WebView2.Core.dll /reference:Desktop\Microsoft.Web.WebView2.WinForms.dll /reference:System.dll /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Web.Extensions.dll /resource:Web\device.js,ui.device.js /resource:Web\display.js,ui.display.js /resource:Web\fonts.css,ui.fonts.css /resource:Web\icons.js,ui.icons.js /resource:Web\index.html,ui.index.html /resource:Web\live.js,ui.live.js /resource:Web\logo.ico,ui.logo.ico /resource:Web\model.js,ui.model.js /resource:Web\pages.js,ui.pages.js /resource:Web\style.css,ui.style.css /resource:Web\ui.js,ui.ui.js Host.cs Wired.cs AssemblyInfo.cs
if errorlevel 1 goto fail
echo Build OK. Keep the complete Desktop folder.
start "" "%CD%\Desktop\PrivateKeyStudio.exe"
popd
exit /b 0
:fail
echo Build failed. Close Studio, check the network and see README_VI.md.
popd
pause
exit /b 1
