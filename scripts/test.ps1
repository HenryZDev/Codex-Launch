param([switch]$Classic, [switch]$Astra)
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'common.ps1')
$scene = Get-LaunchScene -Classic:$Classic -Astra:$Astra
$testDir = Join-Path $projectRoot "work\tests\$($scene.Name)"
$core = Join-Path $testDir 'CoreTests.exe'
Invoke-LaunchCompiler -Output $core -Sources 'src\Core.cs','tests\CoreTests.cs' -Options $scene.Defines
$defaults = Get-Content -LiteralPath (Join-Path $projectRoot $scene.Settings) -Raw | ConvertFrom-Json
& $core ($defaults.MinimumAnimationSeconds.ToString([Globalization.CultureInfo]::InvariantCulture))
if ($LASTEXITCODE -ne 0) { throw 'Core tests failed.' }
if (!$Classic) {
    $tests = Join-Path $testDir 'AstraTests.exe'
    Build-LaunchScene -Scene $scene -Output $tests -ExtraSources 'tests\AstraTests.cs'
    & $tests
    if ($LASTEXITCODE -ne 0) { throw 'Astra scene tests failed.' }
}
