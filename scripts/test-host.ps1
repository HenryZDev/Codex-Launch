param([switch]$Classic, [switch]$Astra)
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'common.ps1')
$scene = Get-LaunchScene -Classic:$Classic -Astra:$Astra
$exe = Join-Path $projectRoot "work\tests\$($scene.Name)\HostTests.exe"
Build-LaunchScene -Scene $scene -Output $exe -HostWindow -ExtraSources 'tests\HostTests.cs' -Options '/main:HostTests'
& $exe
if ($LASTEXITCODE -ne 0) { throw 'Host checks failed.' }
