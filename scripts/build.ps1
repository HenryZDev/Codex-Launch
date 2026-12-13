param([switch]$Classic, [switch]$Astra)
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'common.ps1')
$scene = Get-LaunchScene -Classic:$Classic -Astra:$Astra
$package = Join-Path $projectRoot "dist\$($scene.Package)"
$exe = Join-Path $package $scene.Executable
$options = @('/win32manifest:' + (Join-Path $projectRoot 'src\app.manifest'))

# The installed icon is optional. A clean checkout can preview either scene
# even on a Windows machine where Codex has not yet been installed.
& (Join-Path $PSScriptRoot 'make-icon.ps1') -Optional
$icon = Join-Path $projectRoot 'assets\launcher.ico'
if (Test-Path -LiteralPath $icon) { $options += "/win32icon:$icon" }
Build-LaunchScene -Scene $scene -Output $exe -HostWindow -Windowed -Options $options

Copy-Item -LiteralPath (Join-Path $projectRoot 'src\app.config') -Destination ($exe + '.config') -Force
Copy-Item -LiteralPath (Join-Path $projectRoot 'docs\Usage.md') -Destination (Join-Path $package 'README.md') -Force
Copy-Item -LiteralPath (Join-Path $projectRoot 'LICENSE') -Destination $package -Force
Copy-Item -LiteralPath (Join-Path $PSScriptRoot $scene.Preview) -Destination $package -Force
$settings = Join-Path $package 'settings.json'
if (!(Test-Path -LiteralPath $settings)) {
    Copy-Item -LiteralPath (Join-Path $projectRoot $scene.Settings) -Destination $settings
}
# Preserve the standalone icon path used by older Classic shortcuts.
if ($Classic -and (Test-Path -LiteralPath $icon)) {
    Copy-Item -LiteralPath $icon -Destination (Join-Path $package 'chatgpt.ico') -Force
}
Write-Output "Built $exe"
