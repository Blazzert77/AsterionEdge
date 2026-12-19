$ErrorActionPreference='Stop'
$exe="$env:LOCALAPPDATA\Programs\AsterionEdge\SC-Xeneon-Companion.exe"
function State { try { Invoke-RestMethod http://127.0.0.1:32147/state -TimeoutSec 3 } catch { $null } }
function WaitFor([scriptblock]$ok,[string]$what,[int]$seconds=120) {
  $end=(Get-Date).AddSeconds($seconds)
  while((Get-Date) -lt $end){ $s=State; if(& $ok $s){ return $s }; Start-Sleep 1 }
  Get-Content "$env:LOCALAPPDATA\AsterionEdge\companion.log" -ErrorAction SilentlyContinue | Select-Object -Last 20
  throw "Timeout: $what"
}
function Install($file,$options) { $p=Start-Process $file -ArgumentList $options -PassThru -Wait; Write-Host "$file -> $($p.ExitCode)" }
$old=(Get-Item release/AsterionEdge-Setup-*.exe).FullName; $new=(Get-Item new/AsterionEdge-Setup-*.exe).FullName
$built=(Get-Content widget/manifest.json | ConvertFrom-Json).version

Write-Host '--- 1. The installer of this version replaces a running Companion and starts it again'
Install $old '/VERYSILENT /SUPPRESSMSGBOXES /NORESTART'
Remove-ItemProperty 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run' AsterionEdge
Start-Process $exe '--background'
$s=WaitFor { param($s) $s.update.current -eq '0.4.0' } 'first start'
$setup=Start-Process $new -ArgumentList "/VERYSILENT /SUPPRESSMSGBOXES /NORESTART /UPDATE=1 `"/APPEXE=$exe`"" -PassThru
Start-Sleep 2; Get-Process SC-Xeneon-Companion | Stop-Process -Force
$s=WaitFor { param($s) $s.update.current -eq $built } 'restart after the update'
Write-Host "Running again as $($s.update.current)"
if(Get-ItemProperty 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run' AsterionEdge -ErrorAction SilentlyContinue){ throw 'The update switched the automatic start back on' }
if((Get-Item "$env:LOCALAPPDATA\Programs\AsterionEdge\*.icuewidget").Count -ne 1){ throw 'Old widget files left' }
Get-Process SC-Xeneon-Companion | Stop-Process -Force; $setup.WaitForExit()

Write-Host '--- 2. The button: download from GitHub, check, install'
Install $old '/VERYSILENT /SUPPRESSMSGBOXES /NORESTART'
Start-Process $exe '--background'
$s=WaitFor { param($s) $s.update.available } 'new version announced'
$target=$s.update.latest; Write-Host "Announced: $target"
node -e "const w=new WebSocket('ws://127.0.0.1:32147/events');w.onopen=()=>w.send(JSON.stringify({type:'installUpdate',requestId:'1'}));w.onmessage=e=>{const m=JSON.parse(e.data);if(m.type==='ack'){console.log(JSON.stringify(m));process.exit(m.ok?0:1);}};setTimeout(()=>process.exit(2),8000);"
if($LASTEXITCODE -ne 0){ throw 'Order refused' }
$end=(Get-Date).AddSeconds(240)
do { Start-Sleep 2; $alive=Get-Process SC-Xeneon-Companion -ErrorAction SilentlyContinue; $version=(Get-Item $exe).VersionInfo.ProductVersion } while((Get-Date) -lt $end -and -not ($version -like "$target*" -and -not (Get-Process AsterionEdge-Setup* -ErrorAction SilentlyContinue)))
Get-Content "$env:LOCALAPPDATA\AsterionEdge\companion.log" | Select-Object -Last 8
if($version -notlike "$target*"){ throw "Still $version" }
Write-Host "Installed: $version"
# Versions up to 0.4.1 do not know how to start again after an update.
if([version]$target -ge [version]'0.4.2'){ $s=WaitFor { param($s) $s.update.current -eq $target } 'restart'; Write-Host "Running as $($s.update.current)" }
