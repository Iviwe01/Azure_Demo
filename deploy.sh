#!/bin/bash

# Azure Functions Coffee API Deployment Script
# This script deploys the Coffee API to Azure using Bicep and Azure CLI

set -e  # Exit on any error

# Configuration
RESOURCE_GROUP="coffee-api-rg"
LOCATION="westeurope"
FUNCTION_APP_NAME="coffee-api-functions-app"
DEPLOYMENT_NAME="coffee-api-deployment-$(date +%Y%m%d-%H%M%S)"

echo "🚀 Starting Azure Functions Coffee API Deployment..."
echo "Resource Group: $RESOURCE_GROUP"
echo "Location: $LOCATION"
echo "Function App: $FUNCTION_APP_NAME"

# Check if logged in to Azure
echo "Checking Azure CLI login status..."
if ! az account show &>/dev/null; then
    echo "❌ Not logged in to Azure. Please run 'az login' first."
    exit 1
fi

# Show current subscription
echo "Current Azure subscription:"
az account show --query "{name:name, id:id}" -o table

# Create resource group if it doesn't exist
echo "Creating resource group if it doesn't exist..."
az group create --name $RESOURCE_GROUP --location $LOCATION

# Deploy Bicep template
echo "🔧 Deploying infrastructure using Bicep..."
DEPLOYMENT_RESULT=$(az deployment group create \
    --resource-group $RESOURCE_GROUP \
    --template-file ./infra/main.bicep \
    --parameters ./infra/main.parameters.json \
    --name $DEPLOYMENT_NAME \
    --query "properties.outputs" \
    -o json)

if [ $? -eq 0 ]; then
    echo "✅ Infrastructure deployment successful!"
    echo "Deployment outputs:"
    echo $DEPLOYMENT_RESULT | jq .
else
    echo "❌ Infrastructure deployment failed!"
    exit 1
fi

# Build the .NET application
echo "🔨 Building .NET application..."
dotnet clean
dotnet build --configuration Release

if [ $? -eq 0 ]; then
    echo "✅ Build successful!"
else
    echo "❌ Build failed!"
    exit 1
fi

# Publish the application
echo "📦 Publishing application..."
dotnet publish --configuration Release --output ./publish

if [ $? -eq 0 ]; then
    echo "✅ Publish successful!"
else
    echo "❌ Publish failed!"
    exit 1
fi

# Deploy to Azure Functions
echo "🚀 Deploying to Azure Functions..."
az functionapp deployment source config-zip \
    --resource-group $RESOURCE_GROUP \
    --name $FUNCTION_APP_NAME \
    --src ./publish.zip

# Create zip file for deployment
cd publish
zip -r ../publish.zip .
cd ..

# Deploy the function app code
echo "Deploying function app code..."
az functionapp deployment source config-zip \
    --resource-group $RESOURCE_GROUP \
    --name $FUNCTION_APP_NAME \
    --src publish.zip

if [ $? -eq 0 ]; then
    echo "✅ Function app deployment successful!"
else
    echo "❌ Function app deployment failed!"
    exit 1
fi

# Get function app URL
FUNCTION_URL=$(az functionapp show \
    --resource-group $RESOURCE_GROUP \
    --name $FUNCTION_APP_NAME \
    --query "defaultHostName" \
    -o tsv)

echo "🎉 Deployment Complete!"
echo "Function App URL: https://$FUNCTION_URL"
echo "API Endpoints:"
echo "  - Hello World: https://$FUNCTION_URL/api/hello"
echo "  - Coffee Names: https://$FUNCTION_URL/api/coffee/names"
echo "  - Insert Transaction: https://$FUNCTION_URL/api/coffee/transactions (POST)"
echo "  - Transaction Count: https://$FUNCTION_URL/api/coffee/transactions/count"

# Clean up
rm -f publish.zip
rm -rf publish

echo "🧹 Cleanup complete!"
echo "✨ Your Coffee API is now running in Azure! ✨"