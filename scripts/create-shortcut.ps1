param([switch]$Desktop, [switch]$UpdateIcon, [switch]$Classic, [switch]$Astra)
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'common.ps1')
$scene = Get-LaunchScene -Classic:$Classic -Astra:$Astra
$folder = Join-Path $projectRoot "dist\$($scene.Package)"
$target = Join-Path $folder $scene.Executable
if (!(Test-Path -LiteralPath $target)) { throw "Build $($scene.Name) first using scripts\build.ps1." }
$shortcutFolder = if ($Desktop) { [Environment]::GetFolderPath('Desktop') } else { $projectRoot }
$shortcutPath = Join-Path $shortcutFolder $scene.Shortcut
$exists = Test-Path -LiteralPath $shortcutPath
if ($exists -and !$UpdateIcon) {
    Write-Output "Already exists, left unchanged: $shortcutPath"
    return
}
$shell = New-Object -ComObject WScript.Shell
try {
    $shortcut = $shell.CreateShortcut($shortcutPath)
    if ($exists) {
        if (![string]::Equals($shortcut.TargetPath, $target, [StringComparison]::OrdinalIgnoreCase)) {
            throw 'The existing shortcut points elsewhere and was left unchanged.'
        }
    } else {
        $shortcut.TargetPath = $target
        $shortcut.WorkingDirectory = $folder
        $shortcut.Description = "Open Codex with the $($scene.Name) animation."
    }
    $shortcut.IconLocation = $target + ',0'
    $shortcut.Save()
    Write-Output "Saved $shortcutPath"
} finally {
    [void][Runtime.InteropServices.Marshal]::FinalReleaseComObject($shell)
}
