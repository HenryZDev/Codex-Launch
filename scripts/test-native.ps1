$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'common.ps1')
$exe = Join-Path $projectRoot 'work\tests\NativeTests.exe'
Invoke-LaunchCompiler -Output $exe -Sources 'src\Core.cs','src\Native.cs','src\WindowFader.cs','tests\NativeTests.cs'
& $exe
if ($LASTEXITCODE -ne 0) { throw 'Native checks failed.' }
