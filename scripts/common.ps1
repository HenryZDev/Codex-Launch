# Shared by the build, preview renderer and test scripts. No build side effects
# until a caller requests compiler inputs or compiles a target.
$projectRoot = Split-Path -Parent $PSScriptRoot
$framework = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
$compiler = Join-Path $framework 'csc.exe'

function Get-LaunchScene {
    param([switch]$Classic, [switch]$Astra)
    if ($Classic -and $Astra) { throw 'Choose either -Classic or -Astra.' }
    if ($Classic) {
        return [pscustomobject]@{
            Name = 'Classic'
            Package = 'Codex-Launch'
            Executable = 'Codex Launch.exe'
            Preview = 'Preview Animation.cmd'
            Shortcut = 'Codex (Classic).lnk'
            Settings = 'src\Scenes\Classic\settings.json'
            Sources = @('Classic\ClassicScene.cs')
            Defines = @('/define:CLASSIC')
        }
    }
    # Keep the original Astra output path and explicit -Astra switch working.
    return [pscustomobject]@{
        Name = 'Astra'
        Package = 'Astra'
        Executable = 'Astra.exe'
        Preview = 'Preview Astra.cmd'
        Shortcut = 'Codex (Animated).lnk'
        Settings = 'settings.json'
        Sources = @('Astra\AstraScene.cs', 'Astra\Constellation.cs', 'Astra\Inscription.cs')
        Defines = @()
    }
}

function Invoke-LaunchCompiler {
    param([string]$Output, [string[]]$Sources, [string[]]$Options, [switch]$Windowed)
    $target = if ($Windowed) { '/target:winexe' } else { '/target:exe' }
    $arguments = @('/nologo', '/platform:x64', '/optimize+', '/warnaserror+', '/codepage:65001',
        $target, "/out:$Output", '/r:System.dll', '/r:System.Core.dll', '/r:System.Xaml.dll',
        '/r:System.Web.Extensions.dll')
    foreach ($assembly in 'PresentationCore','PresentationFramework','WindowsBase') {
        $arguments += '/r:' + (Join-Path $framework "WPF\$assembly.dll")
    }
    if ($Options) { $arguments += $Options }
    $arguments += $Sources | ForEach-Object { Join-Path $projectRoot $_ }
    New-Item -ItemType Directory -Force -Path (Split-Path -Parent $Output) | Out-Null
    & $compiler @arguments
    if ($LASTEXITCODE -ne 0) { throw "Compilation failed for $Output." }
}

function Get-AstraSky {
    param([switch]$Rebuild)
    $work = Join-Path $projectRoot 'work\astra'
    $sky = Join-Path $work 'Starlight.png'
    $source = 'tools\Astra\Starlight.cs'
    if ($Rebuild -or !(Test-Path -LiteralPath $sky) -or
        (Get-Item (Join-Path $projectRoot $source)).LastWriteTimeUtc -gt (Get-Item $sky).LastWriteTimeUtc) {
        $generator = Join-Path $work 'Starlight.exe'
        Invoke-LaunchCompiler -Output $generator -Sources $source
        $temp = Join-Path $work "Starlight-$PID.png"
        & $generator $temp
        if ($LASTEXITCODE -ne 0) { throw 'Sky generation failed.' }
        Move-Item -LiteralPath $temp -Destination $sky -Force
    }
    return $sky
}

function Build-LaunchScene {
    param($Scene, [string]$Output, [string[]]$ExtraSources, [string[]]$Options,
        [switch]$HostWindow, [switch]$Windowed, [switch]$RebuildSky)
    $sources = @('src\Core.cs', 'src\Native.cs', 'src\AnimationView.cs')
    if ($HostWindow) { $sources += @('src\WindowFader.cs', 'src\Program.cs') }
    $sources += $Scene.Sources | ForEach-Object { "src\Scenes\$_" }
    if ($ExtraSources) { $sources += $ExtraSources }
    $flags = @($Scene.Defines)
    if ($Options) { $flags += $Options }
    if ($Scene.Name -eq 'Astra') {
        $sky = Get-AstraSky -Rebuild:$RebuildSky
        $flags += "/resource:$sky,Starlight.png"
    }
    Invoke-LaunchCompiler -Output $Output -Sources $sources -Options $flags -Windowed:$Windowed
}
