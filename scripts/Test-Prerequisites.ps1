[CmdletBinding()]
param()

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$requirements = @(
    @{ Name = '.NET SDK'; Command = 'dotnet'; Arguments = @('--version'); MinimumMajor = 10 },
    @{ Name = 'Node.js'; Command = 'node'; Arguments = @('--version'); MinimumMajor = 22 },
    @{ Name = 'npm'; Command = 'npm'; Arguments = @('--version'); MinimumMajor = 10 },
    @{ Name = 'Docker'; Command = 'docker'; Arguments = @('--version'); MinimumMajor = 20 }
)

$failed = $false
foreach ($requirement in $requirements) {
    $command = Get-Command $requirement.Command -ErrorAction SilentlyContinue
    if (-not $command) {
        Write-Error "$($requirement.Name) is not installed or is not on PATH." -ErrorAction Continue
        $failed = $true
        continue
    }

    $rawVersion = (& $requirement.Command @($requirement.Arguments) 2>&1 | Select-Object -First 1).ToString()
    $versionMatch = [regex]::Match($rawVersion, '(?<major>\d+)(\.\d+)+')
    if (-not $versionMatch.Success) {
        Write-Error "Could not determine $($requirement.Name) version from '$rawVersion'." -ErrorAction Continue
        $failed = $true
        continue
    }

    $major = [int]$versionMatch.Groups['major'].Value
    if ($major -lt $requirement.MinimumMajor) {
        Write-Error "$($requirement.Name) $rawVersion is below required major version $($requirement.MinimumMajor)." -ErrorAction Continue
        $failed = $true
        continue
    }

    Write-Host "[ok] $($requirement.Name): $rawVersion"
}

if (Get-Command docker -ErrorAction SilentlyContinue) {
    & docker compose version | Out-Host
    if ($LASTEXITCODE -ne 0) {
        Write-Error 'Docker Compose v2 is required.' -ErrorAction Continue
        $failed = $true
    }
}

if ($failed) {
    throw 'One or more prerequisites are missing or unsupported.'
}

Write-Host 'All local prerequisites are available.'
