param(
    [string]$FlashpointRoot = 'D:\Flashpoint',
    [string]$HostRoot,
    [Parameter(Mandatory = $true)][string]$OutputDirectory,
    [datetime]$Since = (Get-Date).AddHours(-1)
)
$ErrorActionPreference = 'Stop'
New-Item -ItemType Directory -Path $OutputDirectory -Force | Out-Null
$scopedRoots = @([IO.Path]::GetFullPath($FlashpointRoot).TrimEnd('\') + '\')
if ($HostRoot) { $scopedRoots += [IO.Path]::GetFullPath($HostRoot).TrimEnd('\') + '\' }
$processes = @(Get-CimInstance Win32_Process | Where-Object {
    $exe = $_.ExecutablePath
    $exe -and @($scopedRoots | Where-Object { $exe.StartsWith($_, [StringComparison]::OrdinalIgnoreCase) }).Count -gt 0
})
$processes | Select-Object ProcessId,ParentProcessId,Name,ExecutablePath,CommandLine |
    ConvertTo-Json -Depth 4 | Set-Content -LiteralPath (Join-Path $OutputDirectory 'processes.json') -Encoding utf8
$modules = foreach ($proc in $processes) {
    if ($proc.Name -ieq 'plugin-container.exe') {
        # Native Toolhelp32 gives explicit SysWOW64 paths for the x86 game process.
        $snapshotPath = Join-Path $OutputDirectory ("plugin-modules-{0}.json" -f $proc.ProcessId)
        & python (Join-Path $PSScriptRoot 'snapshot_modules.py') --pid $proc.ProcessId --expected-exe $proc.ExecutablePath --out $snapshotPath | Out-Null
        if ($LASTEXITCODE -eq 0) {
            $snapshot = Get-Content -LiteralPath $snapshotPath -Raw | ConvertFrom-Json
            foreach ($module in $snapshot.modules) {
                [pscustomobject]@{
                    pid=$proc.ProcessId; process=$proc.Name; module=$module.name
                    path=$module.path; hash_path=$module.hash_path; sha256=$module.sha256
                    version=$module.file_version; pe_machine=$module.pe_machine
                    path_alias_adjusted=$module.path_alias_adjusted; capture_api='Toolhelp32'
                }
            }
            continue
        }
        Write-Warning "Toolhelp32 capture failed for PID $($proc.ProcessId); no ambiguous fallback hashes collected."
        continue
    }
    try {
        Get-Process -Id $proc.ProcessId -Module -ErrorAction Stop |
            Where-Object { $_.ModuleName -match 'unity|mono|webplayer|igd|d3d|dxgi|wrap_oal' } |
            ForEach-Object {
                [pscustomobject]@{
                    pid = $proc.ProcessId; process = $proc.Name; module = $_.ModuleName
                    path = $_.FileName
                    sha256 = (Get-FileHash -LiteralPath $_.FileName -Algorithm SHA256).Hash.ToLowerInvariant()
                    version = $_.FileVersionInfo.FileVersion
                    capture_api = 'PowerShell Get-Process; system path aliases may need architecture verification'
                }
            }
    } catch { Write-Warning "Could not inspect PID $($proc.ProcessId): $_" }
}
@($modules) | ConvertTo-Json -Depth 4 | Set-Content -LiteralPath (Join-Path $OutputDirectory 'modules.json') -Encoding utf8
Get-CimInstance Win32_VideoController | Select-Object Name,DriverVersion,AdapterRAM,VideoProcessor |
    ConvertTo-Json -Depth 3 | Set-Content -LiteralPath (Join-Path $OutputDirectory 'gpu.json') -Encoding utf8
Get-NetTCPConnection -State Listen | Where-Object { $_.LocalPort -in @(22500,22501,22600) } |
    Select-Object LocalAddress,LocalPort,OwningProcess | ConvertTo-Json -Depth 3 |
    Set-Content -LiteralPath (Join-Path $OutputDirectory 'ports.json') -Encoding utf8
$events = @(Get-WinEvent -FilterHashtable @{LogName='Application';Id=1000,1001;StartTime=$Since} -ErrorAction SilentlyContinue |
    Where-Object { $_.Message -match 'plugin-container|flashpointnavigator|webplayer_win|Unity' } |
    Select-Object TimeCreated,Id,ProviderName,Message)
$events | ConvertTo-Json -Depth 4 | Set-Content -LiteralPath (Join-Path $OutputDirectory 'windows-events.json') -Encoding utf8
Write-Output "Collected scoped process/module/GPU/port/error evidence in $OutputDirectory"
