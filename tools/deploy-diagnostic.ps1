#Requires -Version 5.1
[CmdletBinding(SupportsShouldProcess = $true)]
param(
    [ValidateSet('Install', 'Check', 'Rollback')][string]$Mode = 'Install',
    [string]$BundlePath,
    [ValidatePattern('^[0-9a-fA-F]{64}$')][string]$ExpectedSha256,
    [ValidatePattern('^[a-z0-9][a-z0-9-]{0,47}$')][string]$Tag = 'trace01',
    [string]$FlashpointRoot = 'D:\Flashpoint',
    [string]$EvidenceDir,
    [string]$ReceiptPath,
    [string]$ProxyUrl
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$sourceZipName = 'd66ca361-8381-2257-70e7-1157e1ef6bd2-1711285296243.zip'
$sourceZipHash = 'a1e36ee241918a9fd69095d0dedfc250e2d06377ef00cb21973372e79146e0d6'
$sourceLauncherHash = '424f0926eafecc2e22b68ceccaa0e8a477c4102d028cdf9bb7f9b47220f8b81c'
$sourceBundleName = 'LegoStarWars-QuestForR2D2-1.7.3c-en.unity3d'
$hostPath = 'files.maskofdestiny.com/LEGO/gms/download/StarWars/QuestForR2-D2.zip/QuestForR2-D2'
$bundleName = 'quest-r2d2-' + $Tag + '.unity3d'
$repoRoot = Split-Path -Parent $PSScriptRoot
$fpRoot = [IO.Path]::GetFullPath($FlashpointRoot).TrimEnd('\', '/')
$overrideRoot = [IO.Path]::GetFullPath((Join-Path $fpRoot 'Legacy\middleware_overrides'))
$targetDir = [IO.Path]::GetFullPath((Join-Path $overrideRoot $hostPath))
if (!$EvidenceDir) { $EvidenceDir = Join-Path $repoRoot ('work\deploy\' + $Tag) }
$EvidenceDir = [IO.Path]::GetFullPath($EvidenceDir)
if (!$ReceiptPath) { $ReceiptPath = Join-Path $EvidenceDir 'receipt.json' }
$ReceiptPath = [IO.Path]::GetFullPath($ReceiptPath)

function Get-Sha([string]$Path) {
    return (Get-FileHash -LiteralPath $Path -Algorithm SHA256).Hash.ToLowerInvariant()
}
function Get-BytesSha([byte[]]$Bytes) {
    $hasher = [Security.Cryptography.SHA256]::Create()
    try { return ([BitConverter]::ToString($hasher.ComputeHash($Bytes))).Replace('-', '').ToLowerInvariant() }
    finally { $hasher.Dispose() }
}
function Assert-Within([string]$Path, [string]$Parent) {
    $full = [IO.Path]::GetFullPath($Path)
    $prefix = [IO.Path]::GetFullPath($Parent).TrimEnd('\', '/') + [IO.Path]::DirectorySeparatorChar
    if (!$full.StartsWith($prefix, [StringComparison]::OrdinalIgnoreCase)) {
        throw "Path is outside the permitted directory: $full"
    }
}
function Assert-NoReparse([string]$Path) {
    $current = [IO.Path]::GetFullPath($Path)
    while ($current) {
        if (Test-Path -LiteralPath $current) {
            if ((Get-Item -LiteralPath $current -Force).Attributes -band [IO.FileAttributes]::ReparsePoint) {
                throw "Refusing a reparse point in deployment path: $current"
            }
        }
        $parent = Split-Path -Parent $current
        if (!$parent -or $parent -eq $current) { break }
        $current = $parent
    }
}
function Save-Json([object]$Value, [string]$Path) {
    [IO.File]::WriteAllText($Path, ($Value | ConvertTo-Json -Depth 12), [Text.UTF8Encoding]::new($false))
}
function Write-NewFile([string]$Path, [byte[]]$Bytes) {
    $stream = [IO.File]::Open($Path, [IO.FileMode]::CreateNew, [IO.FileAccess]::Write, [IO.FileShare]::None)
    try { $stream.Write($Bytes, 0, $Bytes.Length) }
    finally { $stream.Dispose() }
}
function Read-Receipt {
    if (!(Test-Path -LiteralPath $ReceiptPath -PathType Leaf)) { throw "Receipt not found: $ReceiptPath" }
    $r = Get-Content -LiteralPath $ReceiptPath -Raw | ConvertFrom-Json
    if ($r.schema -ne 1 -or $r.tag -ne $Tag -or $r.flashpoint_root -ne $fpRoot) {
        throw 'Receipt schema/tag/FlashpointRoot mismatch.'
    }
    if ($r.source_zip_sha256 -ne $sourceZipHash -or @($r.files).Count -ne 2) { throw 'Unexpected receipt contents.' }
    $expectedNames = @($bundleName, 'Launcher.html')
    for ($i = 0; $i -lt 2; $i++) {
        $expectedPath = Join-Path $targetDir $expectedNames[$i]
        if ($r.files[$i].name -ne $expectedNames[$i] -or $r.files[$i].path -ne $expectedPath -or
            $r.files[$i].sha256 -notmatch '^[a-f0-9]{64}$') { throw 'Unexpected receipt target.' }
        Assert-Within $expectedPath $overrideRoot
        Assert-NoReparse $expectedPath
    }
    return $r
}

Assert-Within $targetDir $overrideRoot
Assert-NoReparse $targetDir
Assert-NoReparse $EvidenceDir
Assert-Within $ReceiptPath $EvidenceDir
$configPath = Join-Path $fpRoot 'Server\proxySettings.json'
$config = Get-Content -LiteralPath $configPath -Raw | ConvertFrom-Json
$configDir = Split-Path -Parent $configPath
$resolvedOverrides = @($config.overridePaths | ForEach-Object {
    if ([IO.Path]::IsPathRooted($_)) { [IO.Path]::GetFullPath($_).TrimEnd('\', '/') }
    else { [IO.Path]::GetFullPath((Join-Path $configDir $_)).TrimEnd('\', '/') }
})
if ($resolvedOverrides -notcontains $overrideRoot) { throw "proxySettings.json does not configure $overrideRoot in overridePaths." }
if (!$ProxyUrl) { $ProxyUrl = 'http://127.0.0.1:' + $config.proxyPort }
$proxyUri = [Uri]$ProxyUrl
if (!$proxyUri.IsAbsoluteUri -or !$proxyUri.IsLoopback -or $proxyUri.Scheme -ne 'http' -or $proxyUri.UserInfo) {
    throw 'ProxyUrl must be an explicit HTTP loopback endpoint without credentials.'
}

if ($Mode -eq 'Install') {
    if (!$BundlePath -or !$ExpectedSha256) { throw 'Install requires -BundlePath and -ExpectedSha256.' }
    $BundlePath = (Resolve-Path -LiteralPath $BundlePath).Path
    if ((Get-Sha $BundlePath) -ne $ExpectedSha256.ToLowerInvariant()) { throw 'Diagnostic bundle SHA-256 mismatch.' }
    $sourceZip = Join-Path $fpRoot ('Data\Games\' + $sourceZipName)
    if ((Get-Sha $sourceZip) -ne $sourceZipHash) { throw 'Active source GameZIP SHA-256 mismatch.' }
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $zip = [IO.Compression.ZipFile]::OpenRead($sourceZip)
    try {
        $entry = $zip.GetEntry('content/' + $hostPath + '/Launcher.html')
        if (!$entry) { throw 'Original Launcher.html is missing from source GameZIP.' }
        $input = $entry.Open()
        $memory = [IO.MemoryStream]::new()
        try { $input.CopyTo($memory); [byte[]]$originalLauncher = $memory.ToArray() }
        finally { $input.Dispose(); $memory.Dispose() }
    } finally { $zip.Dispose() }
    if ((Get-BytesSha $originalLauncher) -ne $sourceLauncherHash) { throw 'Original Launcher.html hash mismatch.' }
    # Latin-1 is a byte-preserving round trip; only the two ASCII filenames change.
    $encoding = [Text.Encoding]::GetEncoding(28591)
    $launcherText = $encoding.GetString($originalLauncher)
    if ([regex]::Matches($launcherText, [regex]::Escape($sourceBundleName)).Count -ne 2) {
        throw 'Expected exactly two original bundle references in Launcher.html.'
    }
    $launcherText = $launcherText.Replace($sourceBundleName, $bundleName)
    [byte[]]$launcherBytes = $encoding.GetBytes($launcherText)
    $bundleRef = [regex]::Match($launcherText, [regex]::Escape($bundleName) + '\?[^"<>]+').Value
    if (!$bundleRef) { throw 'Bundle query string could not be preserved.' }
    $files = @(
        [ordered]@{ name = $bundleName; path = (Join-Path $targetDir $bundleName); sha256 = (Get-Sha $BundlePath); created_by_this_receipt = $false; url = ('http://' + $hostPath + '/' + $bundleRef) },
        [ordered]@{ name = 'Launcher.html'; path = (Join-Path $targetDir 'Launcher.html'); sha256 = (Get-BytesSha $launcherBytes); created_by_this_receipt = $false; url = ('http://' + $hostPath + '/Launcher.html') }
    )
    if (Test-Path -LiteralPath $ReceiptPath) {
        $existing = Read-Receipt
        if ($existing.status -ne 'installed') { throw 'This tag already has a receipt. Use a new tag after rollback or inspect an interrupted install.' }
        for ($i = 0; $i -lt 2; $i++) {
            if ($existing.files[$i].sha256 -ne $files[$i].sha256 -or
                !(Test-Path -LiteralPath $files[$i].path -PathType Leaf) -or
                (Get-Sha $files[$i].path) -ne $files[$i].sha256) { throw 'Existing receipt or installed bytes differ; refusing to overwrite.' }
        }
        Write-Output "Already installed with matching receipt: $ReceiptPath"
        return
    }
    foreach ($f in $files) {
        Assert-Within $f.path $overrideRoot
        Assert-NoReparse $f.path
        if (Test-Path -LiteralPath $f.path) {
            if (!(Test-Path -LiteralPath $f.path -PathType Leaf) -or (Get-Sha $f.path) -ne $f.sha256) {
                throw "Refusing to overwrite an existing unknown file: $($f.path)"
            }
        }
    }
    if (!$PSCmdlet.ShouldProcess($targetDir, "Install $Tag diagnostic bundle and Launcher override")) { return }
    [IO.Directory]::CreateDirectory($EvidenceDir) | Out-Null
    [IO.Directory]::CreateDirectory($targetDir) | Out-Null
    $receipt = [ordered]@{
        schema = 1; tag = $Tag; status = 'preparing'; created_utc = [DateTime]::UtcNow.ToString('o')
        flashpoint_root = $fpRoot; override_root = $overrideRoot; source_zip = $sourceZip
        source_zip_sha256 = $sourceZipHash; original_launcher_sha256 = $sourceLauncherHash
        config_path = $configPath; config_sha256 = (Get-Sha $configPath); resolved_override_paths = $resolvedOverrides
        proxy_url = $proxyUri.AbsoluteUri; files = $files
        scope = 'Diagnostic instrumentation only; does not establish a gameplay fix.'
    }
    Save-Json $receipt $ReceiptPath
    [IO.File]::WriteAllBytes((Join-Path $EvidenceDir 'Launcher.original.html'), $originalLauncher)
    [IO.File]::WriteAllBytes((Join-Path $EvidenceDir 'Launcher.expected.html'), $launcherBytes)
    try {
        for ($i = 0; $i -lt 2; $i++) {
            $f = $files[$i]
            if (!(Test-Path -LiteralPath $f.path)) {
                if ($i -eq 0) { [byte[]]$bytes = [IO.File]::ReadAllBytes($BundlePath) }
                else { [byte[]]$bytes = $launcherBytes }
                Write-NewFile $f.path $bytes
                $f.created_by_this_receipt = $true
                Save-Json $receipt $ReceiptPath
            }
            if ((Get-Sha $f.path) -ne $f.sha256) { throw "Installed hash mismatch: $($f.name)" }
        }
        $receipt.status = 'installed'
    } catch {
        $receipt.status = 'install_failed'
        Save-Json $receipt $ReceiptPath
        throw
    }
    Save-Json $receipt $ReceiptPath
    Write-Output "Installed diagnostic $Tag. Receipt: $ReceiptPath"
    Write-Output 'Fully restart the game/browser/server environment, then run -Mode Check. HTTP verification does not prove execution; confirm the diagnostic marker in the new Unity log.'
    return
}

$receipt = Read-Receipt
if ($Mode -eq 'Rollback') {
    if ($receipt.status -eq 'rolled_back') { Write-Output 'Receipt is already rolled back.'; return }
    $owned = @($receipt.files | Where-Object { $_.created_by_this_receipt })
    foreach ($f in $owned) {
        if (Test-Path -LiteralPath $f.path) {
            if (!(Test-Path -LiteralPath $f.path -PathType Leaf) -or (Get-Sha $f.path) -ne $f.sha256) {
                throw "Rollback refused: an owned file has changed: $($f.path)"
            }
        }
    }
    if (!$PSCmdlet.ShouldProcess($targetDir, "Move only hash-matching files owned by $Tag to rollback backup")) { return }
    $backupDir = Join-Path $EvidenceDir ('rollback-' + [DateTime]::UtcNow.ToString('yyyyMMddTHHmmssfffZ'))
    Assert-Within $backupDir $EvidenceDir
    Assert-NoReparse $backupDir
    [IO.Directory]::CreateDirectory($backupDir) | Out-Null
    foreach ($f in $owned) {
        if (Test-Path -LiteralPath $f.path) {
            # Recheck immediately before the move; never remove a changed file.
            Assert-Within $f.path $overrideRoot
            if ((Get-Sha $f.path) -ne $f.sha256) { throw 'File changed during rollback.' }
            Move-Item -LiteralPath $f.path -Destination (Join-Path $backupDir $f.name)
        }
    }
    $receipt.status = 'rolled_back'
    $receipt | Add-Member -NotePropertyName rolled_back_utc -NotePropertyValue ([DateTime]::UtcNow.ToString('o')) -Force
    $receipt | Add-Member -NotePropertyName rollback_backup -NotePropertyValue $backupDir -Force
    Save-Json $receipt $ReceiptPath
    Write-Output "Rollback complete; original GameZIP remains untouched. Backup: $backupDir"
    return
}

if ($receipt.status -ne 'installed') { throw 'Check requires an installed receipt.' }
Add-Type -AssemblyName System.Net.Http
$handler = [Net.Http.HttpClientHandler]::new()
$handler.Proxy = [Net.WebProxy]::new($proxyUri, $false)
$handler.UseProxy = $true
$handler.AllowAutoRedirect = $false
$client = [Net.Http.HttpClient]::new($handler)
$client.Timeout = [TimeSpan]::FromSeconds(30)
$checkDir = Join-Path $EvidenceDir ('http-' + [DateTime]::UtcNow.ToString('yyyyMMddTHHmmssfffZ'))
[IO.Directory]::CreateDirectory($checkDir) | Out-Null
$results = @()
try {
    foreach ($f in $receipt.files) {
        $request = [Net.Http.HttpRequestMessage]::new([Net.Http.HttpMethod]::Get, $f.url)
        $request.Headers.TryAddWithoutValidation('Cache-Control', 'no-cache') | Out-Null
        $request.Headers.TryAddWithoutValidation('Pragma', 'no-cache') | Out-Null
        $response = $null
        try {
            $response = $client.SendAsync($request).GetAwaiter().GetResult()
            $bytes = $response.Content.ReadAsByteArrayAsync().GetAwaiter().GetResult()
            $sha = Get-BytesSha $bytes
            $bodyPath = Join-Path $checkDir $f.name
            [IO.File]::WriteAllBytes($bodyPath, $bytes)
            $headers = [ordered]@{}
            foreach ($h in $response.Headers) { $headers[$h.Key] = $h.Value -join ', ' }
            foreach ($h in $response.Content.Headers) { $headers[$h.Key] = $h.Value -join ', ' }
            $results += [ordered]@{ url = $f.url; status = [int]$response.StatusCode; size_bytes = $bytes.Length; sha256 = $sha; expected_sha256 = $f.sha256; matches = ([int]$response.StatusCode -eq 200 -and $sha -eq $f.sha256); headers = $headers; body_file = $bodyPath }
        } catch {
            $results += [ordered]@{ url = $f.url; matches = $false; error = $_.Exception.Message }
        } finally {
            if ($response) { $response.Dispose() }
            $request.Dispose()
        }
    }
} finally { $client.Dispose(); $handler.Dispose() }
$check = [ordered]@{ checked_utc = [DateTime]::UtcNow.ToString('o'); tag = $Tag; proxy = $proxyUri.AbsoluteUri; results = $results; all_match = (@($results | Where-Object { !$_.matches }).Count -eq 0); scope = 'Actual loopback proxy HTTP responses; Unity/browser cache and managed execution still require runtime log verification.' }
$report = Join-Path $checkDir 'http-check.json'
Save-Json $check $report
Write-Output "HTTP evidence: $report"
if (!$check.all_match) { throw 'Proxy response verification failed; inspect saved bodies and headers. Do not start a gameplay claim.' }
Write-Output 'Both exact HTTP URLs returned 200 and expected bytes. Confirm diagnostic execution in the Unity log next.'
