#!/bin/bash

# 🚀 Azure Functions Deployment Setup Script
# This script helps you set up the Azure resources and GitHub secrets needed for deployment

echo "🚀 Azure Functions Coffee API - Deployment Setup"
echo "================================================"
echo ""

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
NC='\033[0m' # No Color

# Configuration
RESOURCE_GROUP="coffee-api-rg"
LOCATION="West Europe"
FUNCTION_APP_NAME="coffee-api-functions-app"
SERVICE_PRINCIPAL_NAME="github-actions-coffee-api"

echo -e "${BLUE}Step 1: Login to Azure${NC}"
echo "Please login to Azure CLI..."
az login

echo ""
echo -e "${BLUE}Step 2: Get Subscription Information${NC}"
SUBSCRIPTION_ID=$(az account show --query id --output tsv)
echo "Current Subscription ID: $SUBSCRIPTION_ID"

echo ""
echo -e "${BLUE}Step 3: Create Service Principal for GitHub Actions${NC}"
echo "Creating service principal: $SERVICE_PRINCIPAL_NAME"

# Create service principal and capture output
SP_OUTPUT=$(az ad sp create-for-rbac \
  --name "$SERVICE_PRINCIPAL_NAME" \
  --role contributor \
  --scopes "/subscriptions/$SUBSCRIPTION_ID" \
  --sdk-auth)

echo ""
echo -e "${GREEN}✅ Service Principal Created!${NC}"
echo ""
echo -e "${YELLOW}Copy this JSON to your GitHub repository secrets as 'AZURE_CREDENTIALS':${NC}"
echo "========================================================================"
echo "$SP_OUTPUT"
echo "========================================================================"

echo ""
echo -e "${BLUE}Step 4: GitHub Secrets Configuration${NC}"
echo "You need to add these secrets to your GitHub repository:"
echo ""
echo -e "${YELLOW}1. AZURE_CREDENTIALS${NC} (from above)"
echo -e "${YELLOW}2. SQL_CONNECTION_STRING${NC}"
echo "   Value: Server=tcp:azurefunctionsdemo.database.windows.net,1433;Initial Catalog=azurefunctiondb;Persist Security Info=False;User ID=Iviwe01;Password=#1Smallz;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"
echo ""
echo -e "${YELLOW}3. SQL_CONNECTION_STRING_AAD${NC}"
echo "   Value: Server=tcp:azurefunctionsdemo.database.windows.net,1433;Initial Catalog=azurefunctiondb;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;Authentication=Active Directory Default;"

echo ""
echo -e "${BLUE}Step 5: How to add GitHub Secrets${NC}"
echo "1. Go to your GitHub repository"
echo "2. Click Settings → Secrets and variables → Actions"
echo "3. Click 'New repository secret'"
echo "4. Add each secret with the name and value shown above"

echo ""
echo -e "${BLUE}Step 6: Deploy!${NC}"
echo "After adding the secrets:"
echo "1. Commit and push your code to the main branch"
echo "2. GitHub Actions will automatically deploy your functions"
echo "3. Check the Actions tab in your GitHub repository to monitor progress"

echo ""
echo -e "${GREEN}🎉 Setup Complete!${NC}"
echo "Your Azure Functions will be available at:"
echo "https://$FUNCTION_APP_NAME.azurewebsites.net"

echo ""
echo -e "${BLUE}💡 Useful Commands:${NC}"
echo "# Check deployment status"
echo "az functionapp list --resource-group $RESOURCE_GROUP"
echo ""
echo "# Test your function"
echo "curl https://$FUNCTION_APP_NAME.azurewebsites.net/api/Hello_World"
echo ""
echo "# View application logs"
echo "az functionapp logs tail --name $FUNCTION_APP_NAME --resource-group $RESOURCE_GROUP"