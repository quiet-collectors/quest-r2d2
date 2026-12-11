$ErrorActionPreference = 'Stop'
$repo = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
$kit = Join-Path $repo 'tools/acceptance-standalone'
foreach ($file in 'Run-Standalone.ps1','Profile.ps1') {
    $tokens = $null
    $errors = $null
    $null = [Management.Automation.Language.Parser]::ParseFile((Join-Path $kit $file), [ref]$tokens, [ref]$errors)
    if ($errors) { throw $errors[0] }
}
. (Join-Path $kit 'Profile.ps1')
$fixture = Join-Path (Join-Path $repo 'work/acceptance-kit-fixtures') ('accept-' + [Guid]::NewGuid().ToString('N'))
[void][IO.Directory]::CreateDirectory($fixture)
$primary = Join-Path $fixture 'campaign.xml'
$missing = Copy-CampaignSnapshot $fixture (Join-Path $fixture 'missing')
if ($missing.files['campaign.xml'].present) { throw 'Incorrect missing state.' }
$parts = foreach ($c in 0..3) {
    $slots = foreach ($l in 0..14) {
        $win = [int]($c -eq 1 -and $l -lt 2)
        '<lvl id="{0}" won="{1}" scr="{2}" bt="0" ic="3" ek="9" />' -f $l, $win, ($win * 231)
    }
    '<charPrg id="{0}" br="3" lu="1" ju="2" du="0" lrhu="1" fdu="2" fhru="0" fcsu="0">{1}</charPrg>' -f $c, ($slots -join '')
}
[IO.File]::WriteAllText($primary, '<playerPrg schemaVersion="1">' + ($parts -join '') + '</playerPrg>')
$sha = (Get-FileHash $primary).Hash
[IO.File]::WriteAllText($primary + '.bak', '<corrupt')
$snapshot = Copy-CampaignSnapshot $fixture (Join-Path $fixture 'before')
$entry = $snapshot.files['campaign.xml']
if ($entry.sha256 -ne $sha -or $entry.summary.characters[1].missions[0].score -ne 231 -or
    ($entry.summary.characters[1].availableFromCampaignRules -join ',') -ne '1,2,3,4' -or
    ($entry.summary.characters[0].availableFromCampaignRules -join ',') -ne '1,2' -or
    ($entry.summary.characters[1].wonMissions -join ',') -ne '1,2') { throw ('Wrong summary ' + ($entry | ConvertTo-Json -Depth 3)) }
if (-not $snapshot.files['campaign.xml.bak'].parseError) { throw 'Malformed backup must remain separate.' }
if ((Get-FileHash $primary).Hash -ne $sha) { throw 'Primary changed.' }
$summary = Get-Content -Raw (Join-Path $fixture 'before/snapshot.json') | ConvertFrom-Json
if ($summary.files.'campaign.xml'.summary.characters.Count -ne 4) { throw 'Invalid serialized summary.' }
Write-Output ("PASS PS " + $PSVersionTable.PSVersion + "; syntax, absent profile, 4x15 XML slots, scores, unlocks, malformed backup, byte-identical snapshots.")
