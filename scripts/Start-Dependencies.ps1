[CmdletBinding()]
param()

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

if ([string]::IsNullOrWhiteSpace($env:STRATA_POSTGRES_PASSWORD)) {
    throw 'Set STRATA_POSTGRES_PASSWORD in the current shell. Generate a unique local value; do not put it in a tracked file.'
}

$repositoryRoot = Split-Path -Parent $PSScriptRoot
Push-Location $repositoryRoot
try {
    & docker compose up --detach --wait postgres azurite
    if ($LASTEXITCODE -ne 0) {
        throw "docker compose failed with exit code $LASTEXITCODE."
    }
}
finally {
    Pop-Location
}

Write-Host 'PostgreSQL and Azurite are healthy.'
Write-Host 'Keep STRATA_POSTGRES_PASSWORD only in this local shell; it is not written to disk.'
