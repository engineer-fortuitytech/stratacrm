# Infrastructure

`main.bicep` is a subscription-scoped entry point that creates one environment resource group and deploys `platform.bicep` into it. `main.parameters.json` maps Azure Developer CLI environment values into Bicep; no credential value is stored in source.

## Validate locally

```powershell
az bicep build --file ./infra/main.bicep
az deployment sub validate `
  --location eastus2 `
  --template-file ./infra/main.bicep `
  --parameters environmentName=dev location=eastus2 postgresAdminPassword='<ephemeral validation value>'
```

Prefer `az deployment sub what-if` before applying changes. Validation passwords must be unique, short-lived, and never placed in shell history, logs, parameter files, or pull requests.

Development deliberately uses low-cost single-zone SKUs. Production requires a reviewed overlay/parameter set for HA, private endpoints, WAF/API gateway, egress control, backup/restore objectives, alert routing, budgets, and immutable image digests.
