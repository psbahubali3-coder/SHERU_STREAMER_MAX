# run_hidden.ps1 - compile (if needed) and launch IntelSystemReport on localhost:9000 fully hidden
# Run: powershell -ExecutionPolicy Bypass -File .\run_hidden.ps1

$ErrorActionPreference = 'Stop'
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$src  = Join-Path $here 'IntelSystemReport_HEAD_FAST.cs'
$out  = Join-Path $here 'Streamer Panel.exe'
$log  = Join-Path $here 'launcher.log'

function Log([string]$m) {
    $line = "[{0}] {1}" -f (Get-Date -Format 'yyyy-MM-dd HH:mm:ss'), $m
    Add-Content -Path $log -Value $line -Encoding UTF8
}

function Find-Csc {
    if ($env:ROSLYN_CSC -and (Test-Path $env:ROSLYN_CSC)) { return $env:ROSLYN_CSC }
    $candidates = @(
        (Join-Path $here 'csc.exe'),
        (Join-Path $env:TEMP 'opencode\roslyn\tasks\net472\csc.exe'),
        'C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\Roslyn\csc.exe',
        'C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\Roslyn\csc.exe',
        'C:\Program Files\Microsoft Visual Studio\2022\BuildTools\MSBuild\Current\Bin\Roslyn\csc.exe'
    )
    foreach ($c in $candidates) { if ($c -and (Test-Path $c)) { return $c } }
    $vs = Get-ChildItem 'C:\Program Files\Microsoft Visual Studio\*\*\MSBuild\Current\Bin\Roslyn\csc.exe' -ErrorAction SilentlyContinue | Select-Object -First 1
    if ($vs) { return $vs.FullName }
    return $null
}

function Build-Exe {
    if (-not (Test-Path $src)) { throw "Source not found: $src" }
    $csc = Find-Csc
    if (-not $csc) { throw "Roslyn csc.exe not found. Install VS Build Tools / Roslyn or set ROSLYN_CSC." }
    $fx = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319'
    if (-not (Test-Path $fx)) { throw "Framework64 not found: $fx" }
    Log "Building with: $csc"
    Push-Location $fx
    try {
        & $csc /nologo /platform:x64 /optimize+ /unsafe+ /target:exe "/out:$out" /r:System.Numerics.dll $src 2>&1 | ForEach-Object { Log $_ }
        if ($LASTEXITCODE -ne 0) { throw "csc failed with exit code $LASTEXITCODE (see $log)" }
    } finally {
        Pop-Location
    }
    if (-not (Test-Path $out)) { throw "Build reported success but exe missing: $out" }
    Log "Built: $out"
}

function Get-TargetExe {
    # prefer the known name, else newest exe in folder
    if (Test-Path $out) { return $out }
    $fallback = Get-ChildItem -Path $here -Filter '*.exe' -File -ErrorAction SilentlyContinue |
        Where-Object { $_.Name -notmatch '^csc\.exe$' } |
        Sort-Object LastWriteTime -Descending | Select-Object -First 1
    if ($fallback) { return $fallback.FullName }
    return $null
}

# stop existing instances (by known names/process titles)
$names = @('Streamer Panel', 'IntelSystemReport_HEAD_NECK_FAST_OB56_20261218_x64', 'IntelSystemReport_HEAD_NECK_FAST', 'svchost_esp')
foreach ($n in $names) {
    Get-Process -Name $n -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
}
# also kill any process whose exe lives in this folder
Get-Process -ErrorAction SilentlyContinue | Where-Object {
    try { $_.Path -and ($_.Path.StartsWith($here, [System.StringComparison]::OrdinalIgnoreCase)) } catch { $false }
} | Stop-Process -Force -ErrorAction SilentlyContinue
Start-Sleep -Milliseconds 300

$exe = Get-TargetExe
if (-not $exe) {
    Log "No exe found; compiling from source."
    Build-Exe
    $exe = $out
}

Log "Launching hidden: $exe"
# Start fully hidden (no console window). The exe itself also hides its console on normal start.
$proc = Start-Process -FilePath $exe -WorkingDirectory $here -WindowStyle Hidden -PassThru
Log "Started PID=$($proc.Id)"

# wait briefly for the listener, then open the panel
$up = $false
for ($i = 0; $i -lt 20; $i++) {
    Start-Sleep -Milliseconds 250
    try {
        $tcp = New-Object System.Net.Sockets.TcpClient
        $iar = $tcp.BeginConnect('127.0.0.1', 9000, $null, $null)
        $ok = $iar.AsyncWaitHandle.WaitOne(200)
        if ($ok -and $tcp.Connected) { $up = $true; $tcp.Close(); break }
        $tcp.Close()
    } catch { }
}
if ($up) {
    Log "Server is up on http://localhost:9000"
} else {
    Log "Server not detected on :9000 after wait (it may still be starting or require admin)."
}

Write-Output "OK PID=$($proc.Id) URL=http://localhost:9000 LOG=$log"
