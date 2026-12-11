#requires -Version 5.0
function Read-CampaignSummary([string] $File) {
    $settings = New-Object System.Xml.XmlReaderSettings
    $settings.DtdProcessing = [System.Xml.DtdProcessing]::Prohibit
    $settings.XmlResolver = $null
    $settings.MaxCharactersInDocument = 1048576
    $reader = [System.Xml.XmlReader]::Create($File, $settings)
    $xml = New-Object System.Xml.XmlDocument
    $xml.XmlResolver = $null
    try { $xml.Load($reader) } finally { $reader.Dispose() }
    if ($xml.DocumentElement.Name -ne 'playerPrg') { throw 'Expected playerPrg.' }
    $version = $xml.DocumentElement.GetAttribute('schemaVersion')
    if ($version -and $version -ne '1') { throw "Unknown schema $version." }
    $characters = @()
    foreach ($node in $xml.DocumentElement.SelectNodes('charPrg')) {
        $id = [int]::Parse($node.GetAttribute('id'))
        $wins = @()
        $missions = @(foreach ($level in $node.SelectNodes('lvl')) {
            $number = 1 + [int]::Parse($level.GetAttribute('id'))
            $won = [int]::Parse($level.GetAttribute('won'))
            if ($won -eq 1) { $wins += $number }
            [ordered]@{
                mission = $number; won = $won; score = [int]::Parse($level.GetAttribute('scr'))
                brick = [int]::Parse($level.GetAttribute('bt')); items = [int]::Parse($level.GetAttribute('ic'))
                enemies = [int]::Parse($level.GetAttribute('ek'))
            }
        })
        if (($missions.Count -ne 15) -or ((($missions.mission | Sort-Object -Unique) -join ',') -ne ((1..15) -join ','))) {
            throw "Unexpected mission IDs for character $id."
        }
        $available = @(1, 2)
        # LevelUnLockRules.GetLevelStatus unlocks each next pair if both
        # missions in the preceding pair were won. Mission 15 is the last.
        for ($next = 3; $next -le 15; $next += 2) {
            if (($wins -contains ($next - 2)) -and ($wins -contains ($next - 1))) {
                $available += $next
                if ($next -lt 15) { $available += ($next + 1) }
            }
        }
        $upgrades = [ordered]@{}
        foreach ($field in 'lu','ju','du','lrhu','fdu','fhru','fcsu') {
            $upgrades[$field] = [int]::Parse($node.GetAttribute($field))
        }
        $characters += [ordered]@{
            characterId = $id; bricks = [int]::Parse($node.GetAttribute('br')); upgrades = $upgrades
            wonMissions = @($wins | Sort-Object); availableFromCampaignRules = $available; missions = $missions
        }
    }
    if (($characters.Count -ne 4) -or ((($characters.characterId | Sort-Object -Unique) -join ',') -ne '0,1,2,3')) {
        throw 'Unexpected character IDs.'
    }
    [ordered]@{ schemaVersion = $version; characters = $characters }
}

function Save-Json($Value, [string] $File) {
    $encoding = New-Object System.Text.UTF8Encoding($false)
    [IO.File]::WriteAllText($File, (ConvertTo-Json -InputObject $Value -Depth 10) + [Environment]::NewLine, $encoding)
}

function Copy-CampaignSnapshot([string] $ProfileRoot, [string] $Destination) {
    [void][IO.Directory]::CreateDirectory($Destination)
    $snap = [ordered]@{ utc = [DateTime]::UtcNow.ToString('o'); files = [ordered]@{} }
    foreach ($name in 'campaign.xml', 'campaign.xml.bak') {
        $original = Join-Path $ProfileRoot $name
        if (-not [IO.File]::Exists($original)) { $snap.files[$name] = @{ present = $false }; continue }
        $copy = Join-Path $Destination $name
        [IO.File]::Copy($original, $copy, $false)
        $info = [ordered]@{ present = $true; sha256 = (Get-FileHash -LiteralPath $copy -Algorithm SHA256).Hash }
        try { $info.summary = Read-CampaignSummary $copy } catch { $info.parseError = $_.Exception.Message }
        $snap.files[$name] = $info
    }
    Save-Json $snap (Join-Path $Destination 'snapshot.json')
    return $snap
}
