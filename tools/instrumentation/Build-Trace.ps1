[CmdletBinding()]
param(
    [string]$GameZip,
    [string]$OutputDirectory,
    [ValidatePattern('^[A-Za-z0-9._-]+$')][string]$Marker = 'trace01',
    [string]$SevenZip = "$env:ProgramFiles\7-Zip\7z.exe",
    [switch]$IncludeNoop,
    [switch]$Scheduler
)
$ErrorActionPreference = 'Stop'
$repoRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..\..'))
if (-not $GameZip) { $GameZip = Join-Path $repoRoot 'legacy\originals\d66ca361-8381-2257-70e7-1157e1ef6bd2-1711285296243.zip' }
if (-not $OutputDirectory) { $OutputDirectory = Join-Path $repoRoot "work\$Marker" }
$OutputDirectory = [IO.Path]::GetFullPath($OutputDirectory)
function Assert-Hash([string]$Path, [string]$Expected) {
    if ((Get-FileHash -LiteralPath $Path -Algorithm SHA256).Hash -ne $Expected) { throw "Unexpected SHA256: $Path" }
}
Assert-Hash $GameZip 'a1e36ee241918a9fd69095d0dedfc250e2d06377ef00cb21973372e79146e0d6'
$cecilPackage = Join-Path $PSScriptRoot 'vendor\mono.cecil.0.11.6.nupkg'
$lzmaPackage = Join-Path $PSScriptRoot 'vendor\lzma2301.7z'
Assert-Hash $cecilPackage 'd2a23832aaa948ba9a01acc42b5726e34c5f995958f1b30d45c0e7c70b3a72d5'
Assert-Hash $lzmaPackage '317dd834d6bbfd95433488b832e823cd3d4d420101436422c03af88507dd1370'
if (-not (Test-Path -LiteralPath $SevenZip)) { throw 'Supply -SevenZip with an installed 7z.exe path.' }
$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
if (-not (Test-Path -LiteralPath $csc)) { throw '.NET Framework 4 compiler is required.' }
$null = New-Item -ItemType Directory -Force -Path $OutputDirectory
$cecilDir = Join-Path $OutputDirectory 'cecil'
if (-not (Test-Path -LiteralPath $cecilDir)) {
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    [IO.Compression.ZipFile]::ExtractToDirectory($cecilPackage, $cecilDir)
}
$sdkDir = Join-Path $OutputDirectory 'lzma-sdk'
& $SevenZip x $lzmaPackage "-o$sdkDir" 'bin/lzma.exe' -y
if ($LASTEXITCODE -ne 0) { throw 'SDK extraction failed' }
$lzma = Join-Path $sdkDir 'bin\lzma.exe'
Assert-Hash $lzma 'd76c9e67c23f19c039486898211551dc9e30e7b47c6f22da8a4d51064923fbcc'
foreach ($name in @('Mono.Cecil.dll','Mono.Cecil.Rocks.dll')) {
    Copy-Item -LiteralPath (Join-Path $cecilDir "lib\net40\$name") -Destination (Join-Path $OutputDirectory $name) -Force
}
$exe = Join-Path $OutputDirectory 'Instrument.exe'
$cecilDll = Join-Path $OutputDirectory 'Mono.Cecil.dll'
$rocksDll = Join-Path $OutputDirectory 'Mono.Cecil.Rocks.dll'
& $csc '/nologo' "/r:$cecilDll" "/r:$rocksDll" "/out:$exe" (Join-Path $PSScriptRoot 'Instrument.cs')
if ($LASTEXITCODE -ne 0) { throw 'Instrumentation tool compilation failed' }
$bundleTool = Join-Path $PSScriptRoot 'legacy_bundle.py'
$internalDir = Join-Path $OutputDirectory 'internal'
python $bundleTool $GameZip $internalDir --extract
if ($LASTEXITCODE -ne 0) { throw 'Original extraction failed' }
$patchedDll = Join-Path $OutputDirectory "Assembly - CSharp.$Marker.dll"
$instrumentArgs = @((Join-Path $internalDir 'Assembly - CSharp.dll'), $patchedDll, $Marker)
if ($Scheduler) { $instrumentArgs += 'scheduler' }
& $exe @instrumentArgs | Tee-Object -FilePath (Join-Path $OutputDirectory "instrument-$Marker.log")
if ($LASTEXITCODE -ne 0) { throw 'Instrumentation failed' }
$verify = Join-Path $OutputDirectory 'VerifyInstrumentation.exe'
& $csc '/nologo' "/r:$cecilDll" "/r:$rocksDll" "/out:$verify" (Join-Path $PSScriptRoot 'VerifyInstrumentation.cs')
if ($LASTEXITCODE -ne 0) { throw 'Verifier compilation failed' }
& $verify (Join-Path $internalDir 'Assembly - CSharp.dll') $patchedDll $Marker | Tee-Object -FilePath (Join-Path $OutputDirectory "verify-$Marker.log")
if ($LASTEXITCODE -ne 0) { throw 'Non-diagnostic IL difference detected' }
$bundle = Join-Path $OutputDirectory "$Marker.unity3d"
python $bundleTool $GameZip $bundle --dll $patchedDll --lzma $lzma
if ($LASTEXITCODE -ne 0) { throw 'Bundle rebuild/validation failed' }
if ($IncludeNoop) {
    python $bundleTool $GameZip (Join-Path $OutputDirectory 'repack-noop.unity3d') --lzma $lzma
    if ($LASTEXITCODE -ne 0) { throw 'Noop bundle rebuild/validation failed' }
}
Get-FileHash -LiteralPath $bundle -Algorithm SHA256
Write-Output 'Diagnostic candidate only. This command does not install or launch it.'
