# Strata CRM

Strata CRM is an API-first, lightweight B2B customer-acquisition CRM. Phase 1 establishes the walking skeleton: a versioned API foundation, an Angular operations surface, PostgreSQL persistence, health checks, automated contract/build checks, and an Azure deployment foundation.

## Repository layout

| Path | Purpose |
| --- | --- |
| `src/backend` | .NET 10 API, worker, application, domain, contracts, and infrastructure projects |
| `src/frontend` | Angular 22+ application |
| `tests` | Automated backend and frontend tests |
| `docs` | Architecture, API, security, and operational decisions |
| `infra` | Azure Bicep infrastructure |
| `postman` | API smoke collection and local environment |
| `scripts` | Repeatable local and CI-friendly commands |

## Prerequisites

- .NET SDK 10
- Node.js 22 LTS or newer and npm
- Docker Desktop or another Docker Engine with Compose v2
- Azure Developer CLI (`azd`) and Azure CLI for Azure deployments
- PowerShell 7 for the repository scripts

Run the read-only prerequisite check:

```powershell
./scripts/Test-Prerequisites.ps1
```

## Local development

No production or shared credentials belong in this repository. Set an ephemeral PostgreSQL password in the current shell, then start the local dependencies:

```powershell
$env:STRATA_POSTGRES_PASSWORD = [Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(24))
./scripts/Start-Dependencies.ps1
$env:ConnectionStrings__StrataCrm = "Host=localhost;Port=5432;Database=stratacrm;Username=strata;Password=$env:STRATA_POSTGRES_PASSWORD"
$env:Authentication__Mode = "Development"
```

Start the API and UI in separate terminals (copy the connection-string and authentication-mode environment variables into the API terminal):

```powershell
dotnet run --project ./src/backend/StrataCrm.Api/StrataCrm.Api.csproj --launch-profile http
```

```powershell
Set-Location ./src/frontend
npm ci
npm start
```

The local defaults are API `http://localhost:5080`, UI `http://localhost:4200`, PostgreSQL `localhost:5432`, and Azurite Blob Storage `localhost:10000`.

Stop dependencies without deleting their volumes:

```powershell
docker compose stop
```

## Verify the solution

```powershell
./scripts/Invoke-Verification.ps1
./scripts/Test-ApiSmoke.ps1 -BaseUrl http://localhost:5080
```

The API contract is [docs/openapi/strata-crm.v1.yaml](docs/openapi/strata-crm.v1.yaml). Treat it as a reviewed product artifact: update the contract and generated clients in the same pull request as an API change.

## Azure development environment

The Bicep foundation provisions Container Apps, PostgreSQL Flexible Server on a private subnet, Blob Storage, Key Vault, Container Registry, and workspace-based monitoring. It uses managed identities for workload access and accepts the PostgreSQL bootstrap password only as a secure deployment parameter.

```powershell
azd auth login
azd env new dev
azd env set AZURE_RESOURCE_GROUP "<existing-resource-group-name>"
azd env set POSTGRES_ADMIN_PASSWORD ([Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(36)))
azd up
```

The resource group must already exist. Review [docs/deployment.md](docs/deployment.md) before deploying. Development defaults are intentionally cost-conscious and are not a production sizing recommendation.

## Guardrails

- Never commit `.env` files, credentials, connection strings, tokens, customer documents, or exported production data.
- Keep domain/application projects independent of ASP.NET Core, EF Core, Azure SDKs, and UI concerns.
- Code-bearing workflow actions are not executed in-process. See [docs/security/threat-model.md](docs/security/threat-model.md).
- Pull requests must pass contract, backend, frontend, infrastructure, and dependency checks before merge.
