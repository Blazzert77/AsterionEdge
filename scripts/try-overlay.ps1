# On a real Windows: the game is found in an unusual folder, the cockpit opens over the desktop with it, closes after it, and the journal is written.
$ErrorActionPreference='Stop'
$exe="$env:LOCALAPPDATA\Programs\AsterionEdge\SC-Xeneon-Companion.exe";$data="$env:LOCALAPPDATA\AsterionEdge"
function State { try { Invoke-RestMethod http://127.0.0.1:32147/state -TimeoutSec 3 } catch { $null } }
function WaitFor([scriptblock]$ok,[string]$what,[int]$seconds=90) {
  $end=(Get-Date).AddSeconds($seconds); while((Get-Date) -lt $end){ $s=State; if($s -and (& $ok $s)){ return $s }; Start-Sleep 1 }
  Get-Content "$data\companion.log" -ErrorAction SilentlyContinue | Select-Object -Last 25; throw "Timeout: $what"
}
Add-Type -AssemblyName System.Windows.Forms,System.Drawing
Add-Type 'using System;using System.Runtime.InteropServices;public static class W{[DllImport("user32.dll")]public static extern IntPtr GetForegroundWindow();}'
Start-Process (Get-Item new/AsterionEdge-Setup-*.exe).FullName -ArgumentList '/VERYSILENT /SUPPRESSMSGBOXES /NORESTART' -Wait
Start-Process $exe '--background'; $s=WaitFor { param($s) $true } 'first start'; Start-Sleep 3
Get-Process SC-Xeneon-Companion | Stop-Process -Force; Start-Sleep 2
$screen=[System.Windows.Forms.Screen]::PrimaryScreen.DeviceName
$c=Get-Content "$data\config.json" -Raw | ConvertFrom-Json; $c.autoShow=$true; $c.autoShowScreen=$screen; $c.starCitizenPath='Z:\PasIci'; $c | ConvertTo-Json -Depth 8 | Set-Content "$data\config.json"
$branch='C:\Mes jeux bizarres\RSI\StarCitizen\LIVE'; New-Item -ItemType Directory -Force "$branch\Bin64","$branch\USER\Client\0\Profiles\default" | Out-Null
Copy-Item "$env:SystemRoot\System32\PING.EXE" "$branch\Bin64\StarCitizen.exe"; Set-Content "$branch\Game.log" ''
Set-Content "$branch\USER\Client\0\Profiles\default\attributes.xml" '<Attributes><Attr name="GameTelemetry" value="1"/><Attr name="GameTelemetryPassphrase" value="phrase-de-test-42"/></Attributes>'
Start-Process $exe '--background'; $s=WaitFor { param($s) $true } 'start'
if($s.autoShow.visible){ throw 'Shown without the game' }
$before=[W]::GetForegroundWindow()
$game=Start-Process "$branch\Bin64\StarCitizen.exe" -ArgumentList '-n 600 127.0.0.1' -PassThru -WindowStyle Hidden
$s=WaitFor { param($s) $s.running } 'game seen'
$s=WaitFor { param($s) $s.autoShow.visible -and $s.clients -ge 1 } 'cockpit window'
Write-Host "OK window opened with the game, pages linked: $($s.clients), telemetry: $($s.telemetry)"
Start-Sleep 4; if([W]::GetForegroundWindow() -ne $before){ Write-Host 'WARNING the foreground window changed' } else { Write-Host 'OK the focus did not move' }
$b=[System.Windows.Forms.Screen]::PrimaryScreen.Bounds; $bmp=New-Object System.Drawing.Bitmap $b.Width,$b.Height; $g=[System.Drawing.Graphics]::FromImage($bmp); $g.CopyFromScreen($b.Location,[System.Drawing.Point]::Empty,$b.Size)
$small=New-Object System.Drawing.Bitmap $bmp,([int]($b.Width*0.6)),([int]($b.Height*0.6)); $m=New-Object System.IO.MemoryStream; $small.Save($m,[System.Drawing.Imaging.ImageFormat]::Jpeg)
$t=[Convert]::ToBase64String($m.ToArray()); for($i=0;$i -lt $t.Length;$i+=3000){ Write-Host ("IMG "+$t.Substring($i,[Math]::Min(3000,$t.Length-$i))) }
node -e "const w=new WebSocket('ws://127.0.0.1:32147/events');w.onopen=()=>w.send(JSON.stringify({type:'journal',requestId:'1'}));w.onmessage=e=>{const m=JSON.parse(e.data);if(m.type==='ack'){console.log(JSON.stringify(m));process.exit(m.ok?0:1);}};setTimeout(()=>process.exit(2),15000);"
if($LASTEXITCODE -ne 0){ throw 'No journal' }
if(Get-Item "$([Environment]::GetFolderPath('Desktop'))\Asterion*" -ErrorAction SilentlyContinue){ throw 'Something was written on the desktop' }
$j=Get-Item "$data\journaux\Asterion-journal-*.txt" | Select-Object -Last 1; $text=Get-Content $j.FullName -Raw
Write-Host "--- $($j.Name)"; ($text -split "`r`n" | Select-Object -First 62) | ForEach-Object { Write-Host "J $_" }
if($text -match 'phrase-de-test' -or $text.Contains($c.token) -or $text -match "Users\\$env:USERNAME\\"){ throw 'The journal holds private data' }
if($text -notmatch 'Mes jeux bizarres'){ throw 'Game folder not found' }; Write-Host 'OK journal clean, unusual folder found'
Stop-Process $game -Force; $s=WaitFor { param($s) -not $s.autoShow.visible } 'window closed after the game'; Write-Host 'OK window closed after the game'
Get-Process SC-Xeneon-Companion,msedgewebview2 -ErrorAction SilentlyContinue | Stop-Process -Force; Start-Sleep 3; Remove-Item $data -Recurse -Force -ErrorAction SilentlyContinue; exit 0
