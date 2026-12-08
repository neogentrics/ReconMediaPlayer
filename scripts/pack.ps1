# Makes the Windows installer and update files with vpk. The installer test and the release
# both pack through here, so what is proved is what is released.
param(
  [Parameter(Mandatory)] [string] $Publish,   # the folder "dotnet publish" made
  [Parameter(Mandatory)] [string] $Version,
  [Parameter(Mandatory)] [string] $Output,
  [string] $ReleaseNotes
)
$ErrorActionPreference = 'Stop'

$notes = @()
if ($ReleaseNotes) { $notes = '--releaseNotes', $ReleaseNotes }

vpk pack --packId ReconTowers.ReconMediaPlayer --packVersion $Version --packDir $Publish `
  --mainExe ReconMediaPlayer.exe --packTitle 'Recon Media Player' --packAuthors 'Recon Towers' `
  --icon build/icon.ico --outputDir $Output @notes
if ($LASTEXITCODE -ne 0) { throw "Packing $Version failed" }
