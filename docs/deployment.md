# Azure deployment guide

## Development topology

The Bicep foundation creates:

- Azure Container Registry with admin access disabled;
- Azure Container Apps for web, API, and worker with managed identities;
- Log Analytics and workspace-based Application Insights;
- PostgreSQL Flexible Server reachable through a delegated subnet/private DNS;
- a private Blob Storage account with shared-key access disabled;
- Key Vault using RBAC, soft delete, and purge protection;
- least-privilege role assignments for workload identities.

The public entry points are the web app and Phase 1 API. Database traffic stays on the virtual network. A production design should put the API behind Front Door/API Management/WAF, add private endpoints for Storage/Key Vault/Registry, use zone-redundant sizing where supported, and apply an enterprise egress policy.

## Provision and deploy

```powershell
azd auth login
azd env new dev
azd env set AZURE_RESOURCE_GROUP '<existing-resource-group-name>'
azd env set POSTGRES_ADMIN_PASSWORD '<generate a unique value; do not commit it>'
azd up
```

The resource group must exist before deployment. The deploying identity needs Contributor and Role Based Access Control Administrator on that group; resource providers must already be registered at subscription scope. Image deployment also requires AcrPush on the provisioned registry. `infra/main.parameters.json` obtains values from the selected azd environment. The PostgreSQL password is a secure Bicep parameter and is written to Key Vault; it must not appear in command output or application settings as plain text.

Use separate subscriptions or resource groups and separate Key Vaults for development, test, and production. Never promote a database or secrets between environments. Deploy immutable image digests, not mutable tags, for controlled environments.

## Deployment order

1. Validate/lint Bicep and run `az deployment group what-if` against the target resource group.
2. Provision shared resources and role assignments.
3. Build, scan, sign, and push API/worker/web images.
4. Apply database migrations as a one-off, identity-scoped job with backup/rollback evidence.
5. Deploy worker, API, then web; wait for readiness and revision health at each step.
6. Run the Postman smoke collection against the deployment.
7. Observe error rate, latency, outbox backlog, and database saturation before completing rollout.

Do not let application startup perform schema migrations. Prefer backward-compatible expand/migrate/contract database changes so the previous application revision remains viable during rollback.

## Required production decisions

Before production approval, define identity provider/tenant model, DNS and certificates, WAF/API gateway, data residency, retention/backup/restore objectives, PostgreSQL HA and capacity, storage lifecycle, private endpoints/DNS, egress control, alert routing, budget limits, disaster recovery, and break-glass access.
