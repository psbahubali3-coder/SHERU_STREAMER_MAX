# stop_panel.ps1 - kill the hidden panel server cleanly
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$names = @('Streamer Panel', 'IntelSystemReport_HEAD_NECK_FAST_OB56_20261218_x64', 'IntelSystemReport_HEAD_NECK_FAST', 'IntelSystemReport')
foreach ($n in $names) { Get-Process -Name $n -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue }
Get-Process -ErrorAction SilentlyContinue | Where-Object {
    try { $_.Path -and ($_.Path.StartsWith($here, [System.StringComparison]::OrdinalIgnoreCase)) } catch { $false }
} | Stop-Process -Force -ErrorAction SilentlyContinue
Write-Output "stopped"
