param(
    [string]$FlashpointRoot = 'D:\Flashpoint',
    [Parameter(Mandatory = $true)][string]$OutputDirectory,
    [datetime]$Since = (Get-Date).AddHours(-1)
)
$ErrorActionPreference = 'Stop'
New-Item -ItemType Directory -Path $OutputDirectory -Force | Out-Null
$processes = @(Get-CimInstance Win32_Process | Where-Object {
    $_.ExecutablePath -and $_.ExecutablePath.StartsWith($FlashpointRoot + '\', [StringComparison]::OrdinalIgnoreCase)
})
$processes | Select-Object ProcessId,ParentProcessId,Name,ExecutablePath,CommandLine |
    ConvertTo-Json -Depth 4 | Set-Content -LiteralPath (Join-Path $OutputDirectory 'processes.json') -Encoding utf8
$modules = foreach ($proc in $processes) {
    try {
        Get-Process -Id $proc.ProcessId -Module -ErrorAction Stop |
            Where-Object { $_.ModuleName -match 'unity|mono|webplayer|igd|d3d|dxgi|wrap_oal' } |
            ForEach-Object {
                [pscustomobject]@{
                    pid = $proc.ProcessId; process = $proc.Name; module = $_.ModuleName
                    path = $_.FileName
                    sha256 = (Get-FileHash -LiteralPath $_.FileName -Algorithm SHA256).Hash.ToLowerInvariant()
                    version = $_.FileVersionInfo.FileVersion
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
