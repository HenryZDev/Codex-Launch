param(
    [ValidateSet('Blue','Violet')][string]$Palette = 'Blue',
    [switch]$StillOnly,
    [switch]$RebuildSky
)
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'common.ps1')
$output = Join-Path $projectRoot 'outputs'
New-Item -ItemType Directory -Force -Path $output | Out-Null
$options = @()
if ($Palette -eq 'Violet') { $options += '/define:VIOLET_WHITE' }
$exe = Join-Path $projectRoot "work\astra\Render-$Palette.exe"
Build-LaunchScene -Scene (Get-LaunchScene) -Output $exe -Options $options -RebuildSky:$RebuildSky -ExtraSources 'tools\Astra\Render.cs'
$stem = Join-Path $output $(if ($Palette -eq 'Blue') { 'Astra' } else { "Astra-$Palette" })
& $exe "$stem.png" 1440 3.65
if ($LASTEXITCODE -ne 0) { throw 'Still render failed.' }
if (!$StillOnly) {
    Get-Command ffmpeg.exe -ErrorAction Stop | Out-Null
    & $exe "$stem.mp4" 1920
    if ($LASTEXITCODE -ne 0) { throw 'Video render failed.' }
}
Write-Output "Rendered $Palette in $output"
