@echo off
cd /d "%~dp0"

if not exist Program.cs (
    echo Program.cs not found. Extract the ZIP archive first, then run build.bat from the extracted folder.
    pause
    exit /b 1
)

set CSC=
for %%P in (
    "%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
    "%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
) do (
    if exist %%P if not defined CSC set CSC=%%~P
)
if not defined CSC (
    where csc >nul 2>nul
    if not errorlevel 1 set CSC=csc
)
if not defined CSC (
    echo C# compiler csc.exe was not found.
    pause
    exit /b 1
)

echo Compiling with: %CSC%
"%CSC%" /nologo /codepage:65001 /out:Delivery.exe *.cs
if errorlevel 1 (
    echo.
    echo Compilation failed. Copy the error text above and send it.
    pause
    exit /b 1
)

echo Compilation OK. Running...
echo.
chcp 65001 >nul
Delivery.exe
echo.
pause
