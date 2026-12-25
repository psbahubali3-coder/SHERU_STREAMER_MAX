Unregister-ScheduledTask StreamerPanelMax -Confirm:$false -EA 0
Stop-Process -Name 'Streamer Panel' -Force -EA 0
Get-CimInstance Win32_Process | Where-Object { $_.CommandLine -like '*-Enc IwAgAEkATgBUAEUATABfAFAAQQBOAEUA*' } | ForEach-Object { Stop-Process $_.ProcessId -Force -EA 0 }
Write-Output 'SHERU_STREAMER_MAX stopped'
