targetScope = 'resourceGroup'

@description('Name of the Azure Function App')
param functionAppName string = 'coffee-api-functions-app'

@description('Location for all resources')
param location string = resourceGroup().location

@description('SKU for the App Service Plan')
param skuName string = 'FC1'

@description('SKU tier for the App Service Plan')
param skuTier string = 'FlexConsumption'

@description('SQL Server connection string')
@secure()
param sqlConnectionString string

@description('SQL Server AAD connection string')
@secure()
param sqlConnectionStringAAD string

// Storage Account for Azure Functions
resource storageAccount 'Microsoft.Storage/storageAccounts@2023-05-01' = {
  name: 'coffee${uniqueString(resourceGroup().id)}'
  location: location
  sku: {
    name: 'Standard_LRS'
  }
  kind: 'StorageV2'
  properties: {
    accessTier: 'Hot'
    allowBlobPublicAccess: false
    minimumTlsVersion: 'TLS1_2'
    supportsHttpsTrafficOnly: true
  }
}

// Application Insights
resource applicationInsights 'Microsoft.Insights/components@2020-02-02' = {
  name: '${functionAppName}-insights'
  location: location
  kind: 'web'
  properties: {
    Application_Type: 'web'
    Request_Source: 'rest'
  }
}

// App Service Plan using Flex Consumption
resource appServicePlan 'Microsoft.Web/serverfarms@2024-04-01' = {
  name: '${functionAppName}-plan'
  location: location
  sku: {
    name: skuName
    tier: skuTier
  }
  properties: {
    reserved: true // Linux
  }
}

// Azure Function App using Azure Verified Module
module functionApp 'br/public:avm/res/web/site:0.18.0' = {
  name: 'functionApp'
  params: {
    name: functionAppName
    location: location
    kind: 'functionapp,linux'
    serverFarmResourceId: appServicePlan.id
    
    // Function App Configuration for Flex Consumption
    functionAppConfig: {
      deployment: {
        storage: {
          type: 'blobContainer'
          value: '${storageAccount.properties.primaryEndpoints.blob}deployments'
          authentication: {
            type: 'SystemAssignedIdentity'
          }
        }
      }
      scaleAndConcurrency: {
        maximumInstanceCount: 100
        instanceMemoryMB: 2048
      }
      runtime: {
        name: 'dotnet-isolated'
        version: '9.0'
      }
    }

    // Site Configuration
    siteConfig: {
      alwaysOn: false // Not applicable for Flex Consumption
      use32BitWorkerProcess: false
      linuxFxVersion: 'DOTNET-ISOLATED|9.0'
      appSettings: [
        {
          name: 'AzureWebJobsStorage'
          value: 'DefaultEndpointsProtocol=https;AccountName=${storageAccount.name};AccountKey=${storageAccount.listKeys().keys[0].value};EndpointSuffix=${environment().suffixes.storage}'
        }
        {
          name: 'FUNCTIONS_EXTENSION_VERSION'
          value: '~4'
        }
        {
          name: 'FUNCTIONS_WORKER_RUNTIME'
          value: 'dotnet-isolated'
        }
        {
          name: 'APPLICATIONINSIGHTS_CONNECTION_STRING'
          value: applicationInsights.properties.ConnectionString
        }
        {
          name: 'SqlConnectionString'
          value: sqlConnectionString
        }
        {
          name: 'SqlConnectionStringAAD'
          value: sqlConnectionStringAAD
        }
      ]
      ftpsState: 'FtpsOnly'
      minTlsVersion: '1.2'
      healthCheckPath: '/api/health'
    }

    // Security Configuration
    httpsOnly: true
    
    // Managed Identity
    managedIdentities: {
      systemAssigned: true
    }

    // Disable basic auth
    basicPublishingCredentialsPolicies: [
      {
        name: 'ftp'
        allow: false
      }
      {
        name: 'scm'
        allow: false
      }
    ]

    // Application Insights configuration
    configs: [
      {
        name: 'appsettings'
        applicationInsightResourceId: applicationInsights.id
        storageAccountResourceId: storageAccount.id
        storageAccountUseIdentityAuthentication: true
      }
    ]
  }
}

// Outputs
output functionAppName string = functionApp.outputs.name
output functionAppResourceId string = functionApp.outputs.resourceId
output functionAppDefaultHostname string = functionApp.outputs.defaultHostname
output storageAccountName string = storageAccount.name
output applicationInsightsName string = applicationInsights.name
output appServicePlanName string = appServicePlan.name