[CmdletBinding()]
param(
    [string]$BaseUrl = 'http://localhost:5080'
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

if (-not (Get-Command npx -ErrorAction SilentlyContinue)) {
    throw 'npx is required to run the Postman smoke collection.'
}
$repositoryRoot = Split-Path -Parent $PSScriptRoot
$collection = Join-Path $repositoryRoot 'postman/StrataCRM.Phase1.postman_collection.json'

& npx --yes newman@6.2.1 run $collection --env-var "baseUrl=$($BaseUrl.TrimEnd('/'))" --reporters cli --bail
if ($LASTEXITCODE -ne 0) {
    throw 'API smoke tests failed.'
}
