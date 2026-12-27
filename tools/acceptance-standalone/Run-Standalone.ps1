#requires -Version 5.0
[CmdletBinding()]
param(
    [Parameter(Mandatory = $true, Position = 0)] [string] $Player,
    [string] $ResultsRoot = (Join-Path ([Environment]::GetFolderPath('MyDocuments')) 'Quest-R2D2-acceptance')
)
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'Profile.ps1')
$exe = Get-Item -LiteralPath $Player
$data = Join-Path $exe.DirectoryName ($exe.BaseName + '_Data')
if ($exe.Extension -ne '.exe' -or
    -not [IO.File]::Exists((Join-Path $data 'Managed\Assembly-CSharp.dll')) -or
    -not [IO.File]::Exists((Join-Path $exe.DirectoryName 'UnityPlayer.dll'))) {
    throw 'Select QuestForR2D2.exe inside the extracted Windows player folder.'
}
$running = Get-Process -Name $exe.BaseName -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq $exe.FullName }
if ($running) { throw 'Close this Windows player before starting the two-session test.' }

$saves = Join-Path $exe.DirectoryName 'Saves'
$legacy = [IO.Path]::GetFullPath((Join-Path $env:USERPROFILE 'AppData\LocalLow\Quest R2D2 Restoration\The Quest for R2-D2'))
$results = [IO.Path]::GetFullPath($ResultsRoot).TrimEnd('\')
foreach ($protectedFolder in $saves, $legacy) {
    if ($results -eq $protectedFolder -or $results.StartsWith($protectedFolder + '\', [StringComparison]::OrdinalIgnoreCase)) {
        throw 'Choose a results directory outside both Saves and the old LocalLow campaign folder.'
    }
}
$folder = Join-Path $results ((Get-Date -Format 'yyyyMMdd-HHmmss-fff') + '-' + [Guid]::NewGuid().ToString('N').Substring(0,8))
[void][IO.Directory]::CreateDirectory($folder)
$identity = [ordered]@{ executable = $exe.Name; executableSha256 = (Get-FileHash -LiteralPath $exe.FullName).Hash
    campaignDirectory = 'Saves'
    gameAssemblySha256 = (Get-FileHash -LiteralPath (Join-Path $data 'Managed\Assembly-CSharp.dll')).Hash
    unityPlayerSha256 = (Get-FileHash -LiteralPath (Join-Path $exe.DirectoryName 'UnityPlayer.dll')).Hash }
Save-Json $identity (Join-Path $folder 'build.json')

function Write-NetworkSample([string] $File) {
    $sample = [ordered]@{ utc = [DateTime]::UtcNow.ToString('o') }
    try {
        $sample.physicalAdaptersUp = @(Get-NetAdapter -Physical -ErrorAction Stop | Where-Object Status -eq 'Up').Count
    } catch { $sample.adapterObservation = 'unavailable' }
    try {
        $listeners = [Net.NetworkInformation.IPGlobalProperties]::GetIPGlobalProperties().GetActiveTcpListeners()
        $sample.flashpointPortsBoundOnLoopbackOrAny = @($listeners | Where-Object {
            (22500, 22501, 22600 -contains $_.Port) -and (
            [Net.IPAddress]::IsLoopback($_.Address) -or $_.Address.Equals([Net.IPAddress]::Any) -or
            $_.Address.Equals([Net.IPAddress]::IPv6Any))
        } | Select-Object -ExpandProperty Port -Unique)
    } catch { $sample.listenerObservation = 'unavailable' }
    [IO.File]::AppendAllText($File, (ConvertTo-Json $sample -Compress) + [Environment]::NewLine)
}

Write-Host "Results: $folder"
Write-Host "Campaign: $saves"
Write-Host 'Run 1: complete a mission, return to the lobby, start another mission, then exit the game.'
Write-Host 'Run 2: check the saved win, score and map, then try the opposite side and exit.'
$sessions = @()
foreach ($number in 1,2) {
    $run = Join-Path $folder "run-$number"
    [void][IO.Directory]::CreateDirectory($run)
    $log = Join-Path $run 'Player.log'
    $network = Join-Path $run 'network.jsonl'
    $before = Copy-CampaignSnapshot $saves (Join-Path $run 'before')
    Write-Host "Starting run $number of 2."
    Write-NetworkSample $network
    $start = [DateTime]::UtcNow.ToString('o')
    $process = Start-Process -FilePath $exe.FullName -WorkingDirectory $exe.DirectoryName -PassThru -ArgumentList ('-logFile "' + $log + '"')
    $null = $process.Handle
    while (-not $process.WaitForExit(30000)) { Write-NetworkSample $network }
    $exitCode = $process.ExitCode
    Write-NetworkSample $network
    $after = Copy-CampaignSnapshot $saves (Join-Path $run 'after')
    $sessions += [ordered]@{ run = $number; processId = $process.Id; exitCode = $exitCode; startUtc = $start
        endUtc = [DateTime]::UtcNow.ToString('o'); logCreated = [IO.File]::Exists($log)
        profileBefore = $before.files['campaign.xml'].sha256; profileAfter = $after.files['campaign.xml'].sha256 }
    Save-Json $sessions (Join-Path $folder 'sessions.json')
    $process.Dispose()
}
Write-Host "Both processes exited. Results: $folder"
