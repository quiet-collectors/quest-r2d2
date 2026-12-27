# Compare trusted, uninstrumented game assemblies in memory. No Unity profile access.
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$Original,
    [Parameter(Mandatory)][string]$Previous,
    [Parameter(Mandatory)][string]$Current
)
$ErrorActionPreference = 'Stop'

function Read-ScoreSamples([string]$Path, [single[]]$Times) {
    $bytes = [IO.File]::ReadAllBytes((Resolve-Path -LiteralPath $Path).Path)
    $type = [Reflection.Assembly]::Load($bytes).GetType('ScoreManager', $true)
    $counter = $type.GetField('secondsPass', [Reflection.BindingFlags]'Static, NonPublic')
    $remaining = $type.GetMethod('GetSecondsLeft')
    $points = $type.GetMethod('GetTimeScore')
    $time = $type.GetMethod('GetTimer', [Type[]]@())
    foreach ($elapsed in $Times) {
        $counter.SetValue($null, $elapsed)
        [pscustomobject]@{
            timer = $time.Invoke($null, $null)
            left = $remaining.Invoke($null, $null)
            bonus = $points.Invoke($null, $null)
        }
    }
}

# Every whole second up to an hour, plus fractional values around zero.
$times = [single[]]((0..3600) + @(60.25, 1198.99, 1199.25, 1199.95, 1199.9999, 1200.0001, 1200.75, 1200.9999, 1205.25, 1206.276))
$old = Read-ScoreSamples $Original $times
$prior = Read-ScoreSamples $Previous $times
$new = Read-ScoreSamples $Current $times
$rows = for ($i = 0; $i -lt $times.Count; $i++) {
    $t = $times[$i]
    $a = $old[$i]
    $b = $prior[$i]
    $c = $new[$i]
    $expected = [Math]::Max(0, [int][Math]::Truncate(1200.0 - $t))
    if ($a.bonus -ne $b.bonus -or $c.bonus -ne $expected -or
        $c.bonus -ne [Math]::Max(0, $b.bonus) -or
        $a.timer -ne $b.timer -or $b.timer -ne $c.timer -or
        $a.left -ne $b.left -or $b.left -ne $c.left -or
        ($t -ge 1200 -and $c.timer -ne '00:00')) {
        throw "Unexpected time score or timer at $t seconds"
    }
    if ($t -in @(0, 60, 1199, 1200, 1201, 1205, 1260, 1800, 3600) -or $t -ne [Math]::Floor($t)) {
        [ordered]@{seconds=$t; timer=$c.timer; original=$a.bonus; previous=$b.bonus; current=$c.bonus}
    }
}
[ordered]@{
    original_sha256 = (Get-FileHash -LiteralPath $Original).Hash.ToLowerInvariant()
    previous_sha256 = (Get-FileHash -LiteralPath $Previous).Hash.ToLowerInvariant()
    current_sha256 = (Get-FileHash -LiteralPath $Current).Hash.ToLowerInvariant()
    samples_checked = $times.Count
    timer_and_raw_remaining_unchanged = $true
    selected = $rows
} | ConvertTo-Json -Depth 5
