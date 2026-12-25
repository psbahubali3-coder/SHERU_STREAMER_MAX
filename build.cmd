@echo off
setlocal
rem Intel System Report HEAD+NECK - build. Needs Roslyn csc 4.x (C# 8+): the in-box
rem .NET Framework csc.exe is C# 5 and fails on this source.
set "HERE=%~dp0"
set "SRC=%HERE%IntelSystemReport_HEAD_FAST.cs"
set "OUT=%HERE%Streamer Panel.exe"
set "CSC="

if defined ROSLYN_CSC if exist "%ROSLYN_CSC%" set "CSC=%ROSLYN_CSC%"
if not defined CSC if exist "%HERE%csc.exe" set "CSC=%HERE%csc.exe"
if not defined CSC if exist "%TEMP%\opencode\roslyn\tasks\net472\csc.exe" set "CSC=%TEMP%\opencode\roslyn\tasks\net472\csc.exe"
if not defined CSC (
  echo Roslyn csc.exe not found.
  echo Put csc.exe beside this script, or set ROSLYN_CSC to its full path.
  echo It ships in the Microsoft.Net.Compilers.Toolset NuGet package ^(tasks\net472\csc.exe^).
  exit /b 1
)

rem run from the Framework64 folder so the default references (csc.rsp) and System.Numerics.dll resolve
pushd "%WINDIR%\Microsoft.NET\Framework64\v4.0.30319"
"%CSC%" /nologo /platform:x64 /optimize+ /unsafe+ /target:exe "/out:%OUT%" /r:System.Numerics.dll "%SRC%"
popd
if exist "%OUT%" echo Built: %OUT%
endlocal
