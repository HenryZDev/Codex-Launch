param([switch]$SkipShortcut, [switch]$Classic, [switch]$Astra)
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'common.ps1')
$scene = Get-LaunchScene -Classic:$Classic -Astra:$Astra
& (Join-Path $PSScriptRoot 'build.ps1') -Classic:$Classic
if (!$SkipShortcut) { & (Join-Path $PSScriptRoot 'create-shortcut.ps1') -Classic:$Classic }
$package = Join-Path $projectRoot "dist\$($scene.Package)"
$archive = Join-Path $projectRoot "dist\$($scene.Package)-win-x64.zip"

# Only ship runtime files. A user's edited settings and diagnostic logs stay local.
$files = @($scene.Executable, ($scene.Executable + '.config'), 'LICENSE', 'README.md', $scene.Preview) |
    ForEach-Object { Join-Path $package $_ }
$files += Join-Path $projectRoot $scene.Settings
Compress-Archive -LiteralPath $files -DestinationPath $archive -Force
$hash = (Get-FileHash -LiteralPath $archive -Algorithm SHA256).Hash.ToLowerInvariant()
Set-Content -LiteralPath ($archive + '.sha256') -Value ($hash + '  ' + [IO.Path]::GetFileName($archive)) -Encoding ascii
Write-Output "Packaged $archive"
