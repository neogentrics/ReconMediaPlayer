# Proves the Windows installer and updates on a real Windows computer (CI runs it):
# install a test build, play a file with it, update it to a newer test build and then to a plain 1.0.0, check a later
# test build is left alone, and uninstall. Settings and the queue must survive all of it.
# Nothing is published. It installs and uninstalls the app for the current person, so don't run
# it on a computer where you use the app.
param(
  [Parameter(Mandatory)] [string] $Publish,   # the folder "dotnet publish" made
  [Parameter(Mandatory)] [string] $Output,    # gets the installer of the first build
  [string] $First = '0.1.0-alpha.0.1'
)
$ErrorActionPreference = 'Stop'

$id = 'ReconTowers.ReconMediaPlayer'
$feed = Join-Path $env:RUNNER_TEMP 'rmp-feed'
$install = Join-Path $env:LOCALAPPDATA $id
$exe = Join-Path $install 'current\ReconMediaPlayer.exe'
$settings = Join-Path $env:APPDATA 'ReconMediaPlayer\settings.json'
$offer = 'HKCU:\Software\Classes\.mp3\OpenWithProgids'
$found = Join-Path $env:APPDATA 'Recon Towers\app-link\installed\recon-media-player.json'

function Pack([string] $version) {
  & "$PSScriptRoot/pack.ps1" -Publish $Publish -Version $version -Output $feed
}

function Installed {
  $manifest = Join-Path $install 'current\sq.version'
  if (-not (Test-Path $manifest)) { return $null }
  try { return ([xml](Get-Content $manifest -Raw)).package.metadata.version } catch { return $null }
}

function WaitFor([scriptblock] $condition, [string] $what) {
  for ($i = 0; $i -lt 120; $i++) {
    if (& $condition) { return }
    Start-Sleep -Seconds 1
  }
  Get-ChildItem $install -Recurse -Filter *.log | ForEach-Object { Get-Content $_ -Tail 60 }
  throw "Timed out waiting for $what (installed: $(Installed))"
}

function Update([string] $expected) {
  $env:RMP_UPDATE_FEED = $feed
  Start-Process $exe -ArgumentList '--update' -Wait
  WaitFor { (Installed) -eq $expected } "the update to $expected"
  Start-Sleep -Seconds 5   # let the updater finish and let go
}

function Offered { (Test-Path $offer) -and ((Get-Item $offer).Property -contains 'ReconMediaPlayer.Audio') }

# The file the other Recon apps look for, saying where this one is.
function Announced {
  if (-not (Test-Path $found)) { return $false }
  try { $said = Get-Content $found -Raw | ConvertFrom-Json } catch { return $false }
  return $said.id -eq 'recon-media-player' -and $said.protocol -eq 1 -and $said.version -and $said.launch -eq $exe
}

function QueueKept {
  $saved = Get-Content $settings -Raw | ConvertFrom-Json
  if ($saved.Queue.Items[0].Title -ne 'Kept through updates' -or $saved.Volume -ne 37) {
    throw "The settings or the queue were lost: $(Get-Content $settings -Raw)"
  }
}

Pack $First
New-Item -ItemType Directory -Force $Output | Out-Null
Copy-Item (Join-Path $feed "$id-win-Setup.exe") (Join-Path $Output 'ReconMediaPlayer-Setup.exe')

Write-Host "== Install $First"
Start-Process (Join-Path $feed "$id-win-Setup.exe") -ArgumentList '--silent' -Wait
WaitFor { (Installed) -eq $First -and (Test-Path $exe) } 'the install'
WaitFor { Offered } 'the Open With entry'
WaitFor { Announced } 'the installed file'
# The installer may start the app itself.
Start-Sleep -Seconds 5
Get-Process ReconMediaPlayer -ErrorAction SilentlyContinue | Stop-Process -Force

# The licences travel with the installed app.
$texts = @(Get-ChildItem "$PSScriptRoot/../licenses" -Filter *.txt | ForEach-Object { "licenses\$($_.Name)" })
$texts += 'LICENSE', 'THIRD_PARTY_NOTICES.md', 'licenses\dotnet-LICENSE.txt', 'licenses\dotnet-THIRD-PARTY-NOTICES.txt'
$missing = @($texts | Where-Object { -not (Test-Path (Join-Path $install "current\$_")) })
if ($missing) { throw "Not installed: $($missing -join ', ')" }
Write-Host "$($texts.Count) licence and notice files installed"

New-Item -ItemType Directory -Force (Split-Path $settings) | Out-Null

# Opened the way "Open with" does it. The app notes its place every few seconds, and notes zero
# unless the engine is playing, so a place past the start means it really plays.
Write-Host '== The installed app plays a file'
$clip = Join-Path $env:RUNNER_TEMP 'rmp-clip.mp4'
ffmpeg -hide_banner -loglevel error -y -f lavfi -i testsrc=size=320x240:rate=25 `
  -f lavfi -i sine=frequency=440 -t 60 -c:v mpeg4 -c:a aac $clip
if ($LASTEXITCODE -ne 0) { throw 'ffmpeg could not make the test clip' }
# No looking for updates, or a real release newer than this test build would be installed.
'{ "CheckUpdates": false }' | Set-Content $settings -Encoding utf8
function Place {
  try {
    $queue = (Get-Content $settings -Raw | ConvertFrom-Json).Queue
    if ($queue.Items[$queue.Current].Path -eq $clip) { return $queue.Position }
  } catch { }
  return 0
}
$app = Start-Process $exe -ArgumentList "`"$clip`"" -PassThru
try {
  WaitFor { (Place) -gt 3 } 'the position to move'
} catch {
  Get-Content $settings -Raw
  throw
}
Write-Host "Playing: $(Place) seconds in"
$app.Refresh()
if (-not $app.CloseMainWindow()) { throw 'The window would not close' }
if (-not $app.WaitForExit(30000)) { throw 'The app did not exit' }
Remove-Item $clip

@'
{ "Volume": 37, "CheckUpdates": false,
  "Queue": { "Items": [ { "Path": "C:\\nowhere\\song.mp3", "Title": "Kept through updates", "Problem": 0 } ],
             "Current": 0, "Position": 12, "Duration": 60 } }
'@ | Set-Content $settings -Encoding utf8

Write-Host '== The installed app starts, keeps its place and closes'
$app = Start-Process $exe -PassThru
WaitFor { $app.Refresh(); $app.HasExited -or $app.MainWindowHandle -ne 0 } 'the window'
if ($app.HasExited) { throw "The installed app stopped by itself with code $($app.ExitCode)" }
Start-Sleep -Seconds 8
if (-not $app.CloseMainWindow()) { throw 'The window would not close' }
if (-not $app.WaitForExit(30000)) { throw 'The app did not exit' }
QueueKept

Write-Host '== Update to a newer test build'
Pack '0.1.0-alpha.1'
Update '0.1.0-alpha.1'
QueueKept

Write-Host '== Update from a test build to 1.0.0'
Pack '1.0.0'
Update '1.0.0'
QueueKept

Write-Host '== 1.0.0 is not offered a later test build'
Pack '1.1.0-alpha.1'
Start-Process $exe -ArgumentList '--update' -Wait
Start-Sleep -Seconds 15
if ((Installed) -ne '1.0.0') { throw "A test build was installed over a normal release: $(Installed)" }
if (-not (Offered)) { throw 'The Open With entry was lost in updating' }
if (-not (Announced)) { throw 'The installed file is missing or wrong after updating' }

Write-Host '== Uninstall'
Start-Process (Join-Path $install 'Update.exe') -ArgumentList 'uninstall', '--silent' -Wait
WaitFor { -not (Test-Path $exe) } 'the uninstall'
if (Offered) { throw 'The Open With entry was left behind' }
if (Test-Path $found) { throw 'The installed file was left behind' }
QueueKept
Write-Host 'Installer and updates: all good.'
