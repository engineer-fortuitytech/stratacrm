# Infrastructure

`main.bicep` is a resource-group-scoped entry point that deploys `platform.bicep` into an existing resource group. `azure.yaml` obtains the group name from `AZURE_RESOURCE_GROUP`; `main.parameters.json` maps the remaining Azure Developer CLI environment values into Bicep. No credential value is stored in source.

## Validate locally

```powershell
az bicep build --file ./infra/main.bicep
az deployment group validate `
  --resource-group '<existing-resource-group-name>' `
  --template-file ./infra/main.bicep `
  --parameters environmentName=dev location=eastus2 postgresAdminPassword='<ephemeral validation value>'
```

Prefer `az deployment group what-if` before applying changes. Validation passwords must be unique, short-lived, and never placed in shell history, logs, parameter files, or pull requests.

Development deliberately uses low-cost single-zone SKUs. Production requires a reviewed overlay/parameter set for HA, private endpoints, WAF/API gateway, egress control, backup/restore objectives, alert routing, budgets, and immutable image digests.
