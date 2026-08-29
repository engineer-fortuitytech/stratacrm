targetScope = 'subscription'

@description('Short azd environment name, such as dev or test.')
@minLength(2)
@maxLength(20)
param environmentName string

@description('Primary Azure region for the development environment.')
param location string

@description('Bootstrap administrator login for PostgreSQL. Applications do not use this identity after workload identities are configured.')
param postgresAdminLogin string = 'strataadmin'

@secure()
@description('Unique bootstrap password supplied from the azd environment. It is written to Key Vault and never output.')
param postgresAdminPassword string

@description('Common resource tags used for ownership and cost attribution.')
param tags object = {
  application: 'strata-crm'
  environment: environmentName
  managedBy: 'azd-bicep'
}

var resourceGroupName = 'rg-strata-${environmentName}'

resource resourceGroup 'Microsoft.Resources/resourceGroups@2024-03-01' = {
  name: resourceGroupName
  location: location
  tags: tags
}

module platform './platform.bicep' = {
  name: 'strata-platform-${environmentName}'
  scope: resourceGroup
  params: {
    environmentName: environmentName
    location: location
    postgresAdminLogin: postgresAdminLogin
    postgresAdminPassword: postgresAdminPassword
    tags: tags
  }
}

output AZURE_LOCATION string = location
output AZURE_RESOURCE_GROUP string = resourceGroup.name
output AZURE_CONTAINER_REGISTRY_ENDPOINT string = platform.outputs.containerRegistryEndpoint
output SERVICE_API_RESOURCE_NAME string = platform.outputs.apiResourceName
output SERVICE_API_URI string = platform.outputs.apiUri
output SERVICE_WORKER_RESOURCE_NAME string = platform.outputs.workerResourceName
output SERVICE_WEB_RESOURCE_NAME string = platform.outputs.webResourceName
output SERVICE_WEB_URI string = platform.outputs.webUri
