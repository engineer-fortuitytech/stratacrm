[CmdletBinding()]
param(
    [string]$Contract = 'docs/openapi/strata-crm.v1.yaml',
    [string]$RedoclyVersion = '2.49.0',
    [switch]$CheckGeneratedClient
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$repositoryRoot = Split-Path -Parent $PSScriptRoot
$contractPath = Join-Path $repositoryRoot $Contract
if (-not (Test-Path -LiteralPath $contractPath -PathType Leaf)) {
    throw "OpenAPI contract not found: $contractPath"
}

Push-Location $repositoryRoot
try {
    & npx --yes "@redocly/cli@$RedoclyVersion" lint $Contract
    if ($LASTEXITCODE -ne 0) {
        throw 'OpenAPI lint failed.'
    }

    if ($CheckGeneratedClient) {
        $frontendPath = Join-Path $repositoryRoot 'src/frontend'
        $packageJson = Get-Content (Join-Path $frontendPath 'package.json') -Raw | ConvertFrom-Json
        if ($packageJson.scripts.PSObject.Properties.Name -contains 'api:generate') {
            Push-Location $frontendPath
            try {
                & npm run api:generate
                if ($LASTEXITCODE -ne 0) {
                    throw 'Angular API client generation failed.'
                }
            }
            finally {
                Pop-Location
            }

            & git diff --exit-code -- src/frontend
            if ($LASTEXITCODE -ne 0) {
                throw 'Generated Angular API client is not synchronized with the OpenAPI contract.'
            }
        }
        else {
            Write-Warning 'Frontend script api:generate is not defined yet; client drift check was skipped.'
        }
    }
}
finally {
    Pop-Location
}
