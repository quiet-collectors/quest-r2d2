[CmdletBinding()]
param(
    [string] $UnityEditor = "$env:ProgramFiles\Unity\Hub\Editor\6000.3.30f1\Editor\Unity.exe",
    [string] $OutputDirectory,
    [string] $ProjectPath
)

$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
$project = if ($ProjectPath) { (Resolve-Path -LiteralPath $ProjectPath).Path } else { Join-Path $root 'unity-project' }
$stamp = Get-Date -Format 'yyyyMMdd-HHmmss-fff'
if (-not $OutputDirectory) { $OutputDirectory = Join-Path $root "work/build-$stamp" }
$output = [IO.Path]::GetFullPath($OutputDirectory)
$log = Join-Path $root "work/editor-build-$stamp.log"
if (-not (Test-Path -LiteralPath $UnityEditor -PathType Leaf)) {
    throw "Unity Editor 6000.3.30f1 is required at build time. Supply its path with -UnityEditor."
}
if ((Test-Path -LiteralPath $output) -and (Get-ChildItem -Force -LiteralPath $output)) {
    throw "Choose a new or empty output directory: $output"
}
if (-not (Test-Path -LiteralPath (Join-Path $project 'ProjectSettings/EditorBuildSettings.asset'))) {
    throw 'Restore the original scenes and build settings before building the Windows player.'
}
New-Item -ItemType Directory -Path (Split-Path $log) -Force | Out-Null
$arguments = @('-batchmode','-nographics','-quit','-projectPath', ('"{0}"' -f $project),
    '-buildTarget','Win64','-executeMethod','QuestR2D2.EditorTools.QuestWindowsBuild.Build',
    '-questOutput', ('"{0}"' -f $output), '-logFile', ('"{0}"' -f $log))
$process = Start-Process -FilePath $UnityEditor -ArgumentList $arguments -PassThru -Wait -WindowStyle Hidden
if ($process.ExitCode -ne 0) {
    throw "Unity exited with code $($process.ExitCode). Inspect $log"
}
foreach ($member in 'QuestForR2D2.exe','QuestForR2D2_Data','UnityPlayer.dll') {
    if (-not (Test-Path -LiteralPath (Join-Path $output $member))) {
        throw "Unity returned without producing $member. Inspect $log"
    }
}
Write-Output "Built Windows player in $output. Unity log: $log"
