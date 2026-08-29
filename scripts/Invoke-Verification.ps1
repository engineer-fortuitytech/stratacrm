[CmdletBinding()]
param(
    [switch]$SkipRestore
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$repositoryRoot = Split-Path -Parent $PSScriptRoot
$solution = Join-Path $repositoryRoot 'src/backend/StrataCrm.Backend.slnx'
$frontend = Join-Path $repositoryRoot 'src/frontend'

& (Join-Path $PSScriptRoot 'Test-OpenApi.ps1') -CheckGeneratedClient

if (-not $SkipRestore) {
    & dotnet restore $solution
    if ($LASTEXITCODE -ne 0) { throw 'Backend restore failed.' }
}

& dotnet build $solution --configuration Release --no-restore
if ($LASTEXITCODE -ne 0) { throw 'Backend build failed.' }

& dotnet test $solution --configuration Release --no-build --no-restore
if ($LASTEXITCODE -ne 0) { throw 'Backend tests failed.' }

Push-Location $frontend
try {
    if (-not $SkipRestore) {
        & npm ci
        if ($LASTEXITCODE -ne 0) { throw 'Frontend restore failed.' }
    }

    & npm run build
    if ($LASTEXITCODE -ne 0) { throw 'Frontend build failed.' }

    & npm run test:ci
    if ($LASTEXITCODE -ne 0) { throw 'Frontend tests failed.' }
}
finally {
    Pop-Location
}

Write-Host 'All verification stages passed.'
