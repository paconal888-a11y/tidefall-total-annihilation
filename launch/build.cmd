@echo off
setlocal
pushd "%~dp0" || exit /b 2
"%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /platform:x64 /target:winexe /optimize+ /debug- /codepage:65001 /r:System.Windows.Forms.dll /r:System.Drawing.dll /out:Tidefall.exe Tidefall.cs
set "err=%errorlevel%"
popd
exit /b %err%