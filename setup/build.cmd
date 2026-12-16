@echo off
setlocal
pushd "%~dp0" || exit /b 1
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" (
  echo Install .NET Framework 4.8 on Windows x64 first. 1>&2
  popd
  exit /b 1
)
"%CSC%" /nologo /codepage:65001 /target:winexe /platform:x64 /optimize+ /warnaserror+ /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.IO.Compression.dll /out:Tidefall-Setup.exe Tidefall-Setup.cs
set "err=%errorlevel%"
popd
exit /b %err%

