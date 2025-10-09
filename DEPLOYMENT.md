# 🚀 Azure Functions Cloud Deployment Guide

This guide explains how to deploy your Azure Functions Coffee API to Azure Cloud using GitHub Actions with Infrastructure as Code (Bicep).

## 📋 What's Happening in the Deployment

### 🏗️ **Infrastructure as Code (Bicep)**
Your `infra/main.bicep` file defines:
- **Storage Account**: For Azure Functions runtime storage
- **Application Insights**: For monitoring and telemetry
- **App Service Plan**: Using Flex Consumption (FC1) - the recommended plan
- **Function App**: Your actual Functions hosting environment
- **Security**: HTTPS-only, managed identity, secure connection strings

### 🔄 **CI/CD Pipeline (GitHub Actions)**
The deployment pipeline has 4 stages:

1. **Build**: Compiles .NET code, runs tests, creates deployment package
2. **Deploy Infrastructure**: Creates Azure resources using Bicep
3. **Deploy Function App**: Deploys your code to the Function App
4. **Test Deployment**: Verifies the deployment works

## 🔐 Required GitHub Secrets

You need to configure these secrets in your GitHub repository:

### 1. Azure Service Principal (`AZURE_CREDENTIALS`)
```json
{
  "clientId": "your-client-id",
  "clientSecret": "your-client-secret",
  "subscriptionId": "your-subscription-id",
  "tenantId": "your-tenant-id"
}
```

### 2. Database Connection Strings
- `SQL_CONNECTION_STRING`: Your SQL Server connection string
- `SQL_CONNECTION_STRING_AAD`: Azure AD authentication string

### 3. Function App Publish Profile (`AZURE_FUNCTIONAPP_PUBLISH_PROFILE`)
- Download from Azure Portal after first deployment

## 🚀 Deployment Steps

### Step 1: Set Up Azure Service Principal

Run these commands in Azure CLI:

```bash
# Create a service principal for GitHub Actions
az ad sp create-for-rbac --name "github-actions-coffee-api" \
  --role contributor \
  --scopes /subscriptions/YOUR-SUBSCRIPTION-ID \
  --sdk-auth

# This will output JSON - copy it to AZURE_CREDENTIALS secret
```

### Step 2: Configure GitHub Secrets

1. Go to your repository → Settings → Secrets and variables → Actions
2. Add these secrets:

```
AZURE_CREDENTIALS={"clientId":"...","clientSecret":"...","subscriptionId":"...","tenantId":"..."}
SQL_CONNECTION_STRING=Server=tcp:azurefunctionsdemo.database.windows.net,1433;Initial Catalog=azurefunctiondb;Persist Security Info=False;User ID=Iviwe01;Password=#1Smallz;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;
SQL_CONNECTION_STRING_AAD=Server=tcp:azurefunctionsdemo.database.windows.net,1433;Initial Catalog=azurefunctiondb;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;Authentication=Active Directory Default;
```

### Step 3: Push to GitHub

```bash
git add .
git commit -m "Add GitHub Actions deployment pipeline"
git push origin main
```

### Step 4: Monitor Deployment

1. Go to your GitHub repository → Actions tab
2. Watch the deployment pipeline run
3. Check the logs for any issues

## 🔧 What Happens After Deployment

### Azure Resources Created:
- **Resource Group**: `coffee-api-rg`
- **Function App**: `coffee-api-functions-app`
- **Storage Account**: `coffee{uniqueString}`
- **App Service Plan**: `coffee-api-functions-app-plan`
- **Application Insights**: `coffee-api-functions-app-insights`

### Environment Variables Configured:
- `SqlConnectionString`: Your database connection
- `SqlConnectionStringAAD`: Azure AD connection
- `FUNCTIONS_WORKER_RUNTIME`: dotnet-isolated
- `FUNCTIONS_EXTENSION_VERSION`: ~4
- `AzureWebJobsStorage`: Function storage
- `APPLICATIONINSIGHTS_CONNECTION_STRING`: Monitoring

### Your Function Endpoints:
- `https://coffee-api-functions-app.azurewebsites.net/api/Hello_World`
- `https://coffee-api-functions-app.azurewebsites.net/api/Calculator_Trigger/5/10`
- `https://coffee-api-functions-app.azurewebsites.net/api/database/test`
- And all other endpoints...

## 🔍 Understanding the Deployment Flow

### Local Settings vs Cloud Settings

**Local Development** (`local.settings.json`):
```json
{
  "Values": {
    "SqlConnectionString": "Server=azurefunctionsdemo...",
    "FUNCTIONS_WORKER_RUNTIME": "dotnet-isolated"
  }
}
```

**Cloud Deployment** (Environment Variables):
- Stored securely in Azure Function App Settings
- Configured via GitHub Actions from GitHub Secrets
- No hardcoded secrets in your code!

### Security Best Practices Applied:
1. ✅ Connection strings stored as secrets
2. ✅ HTTPS-only communication
3. ✅ Managed Identity for Azure resources
4. ✅ Minimal permissions (contributor role)
5. ✅ TLS 1.2 minimum
6. ✅ Secure storage authentication

## 🎯 Next Steps After Deployment

1. **Test Your Functions**: Use the URLs provided in the deployment output
2. **Monitor**: Check Application Insights for performance metrics
3. **Scale**: Flex Consumption automatically scales based on demand
4. **Secure**: Consider adding authentication to your functions
5. **Database**: Initialize your database using the deployment endpoints

## 🔧 Troubleshooting

### Common Issues:
1. **Secrets not configured**: Check GitHub repository secrets
2. **Service principal permissions**: Ensure contributor role
3. **Database connection**: Verify connection strings
4. **Function not responding**: Check Application Insights logs

### Testing Commands:
```bash
# Test Hello World function
curl https://coffee-api-functions-app.azurewebsites.net/api/Hello_World

# Test Calculator function
curl "https://coffee-api-functions-app.azurewebsites.net/api/Calculator_Trigger/5/10"

# Test Database connection
curl https://coffee-api-functions-app.azurewebsites.net/api/database/test
```

## 🎉 Congratulations!

You now have a fully automated CI/CD pipeline that:
- ✅ Builds your .NET code
- ✅ Deploys infrastructure with Bicep
- ✅ Deploys your functions to Azure
- ✅ Configures environment variables securely
- ✅ Tests the deployment
- ✅ Provides monitoring and scaling

Your coffee API is now running in the cloud! ☁️☕