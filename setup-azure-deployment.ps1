# 🚀 Azure Functions Deployment Setup Script (PowerShell)
# This script helps you set up the Azure resources and GitHub secrets needed for deployment

Write-Host "🚀 Azure Functions Coffee API - Deployment Setup" -ForegroundColor Blue
Write-Host "================================================" -ForegroundColor Blue
Write-Host ""

# Configuration
$RESOURCE_GROUP = "coffee-api-rg"
$LOCATION = "West Europe"
$FUNCTION_APP_NAME = "coffee-api-functions-app"
$SERVICE_PRINCIPAL_NAME = "github-actions-coffee-api"

Write-Host "Step 1: Login to Azure" -ForegroundColor Blue
Write-Host "Please login to Azure CLI..."
az login

Write-Host ""
Write-Host "Step 2: Get Subscription Information" -ForegroundColor Blue
$SUBSCRIPTION_ID = az account show --query id --output tsv
Write-Host "Current Subscription ID: $SUBSCRIPTION_ID" -ForegroundColor Green

Write-Host ""
Write-Host "Step 3: Create Service Principal for GitHub Actions" -ForegroundColor Blue
Write-Host "Creating service principal: $SERVICE_PRINCIPAL_NAME"

# Create service principal and capture output
$SP_OUTPUT = az ad sp create-for-rbac `
  --name "$SERVICE_PRINCIPAL_NAME" `
  --role contributor `
  --scopes "/subscriptions/$SUBSCRIPTION_ID" `
  --sdk-auth

Write-Host ""
Write-Host "✅ Service Principal Created!" -ForegroundColor Green
Write-Host ""
Write-Host "Copy this JSON to your GitHub repository secrets as 'AZURE_CREDENTIALS':" -ForegroundColor Yellow
Write-Host "========================================================================"
Write-Host "$SP_OUTPUT" -ForegroundColor White
Write-Host "========================================================================"

Write-Host ""
Write-Host "Step 4: GitHub Secrets Configuration" -ForegroundColor Blue
Write-Host "You need to add these secrets to your GitHub repository:"
Write-Host ""
Write-Host "1. AZURE_CREDENTIALS" -ForegroundColor Yellow -NoNewline
Write-Host " (from above)"
Write-Host "2. SQL_CONNECTION_STRING" -ForegroundColor Yellow
Write-Host "   Value: Server=tcp:azurefunctionsdemo.database.windows.net,1433;Initial Catalog=azurefunctiondb;Persist Security Info=False;User ID=Iviwe01;Password=#1Smallz;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"
Write-Host ""
Write-Host "3. SQL_CONNECTION_STRING_AAD" -ForegroundColor Yellow
Write-Host "   Value: Server=tcp:azurefunctionsdemo.database.windows.net,1433;Initial Catalog=azurefunctiondb;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;Authentication=Active Directory Default;"

Write-Host ""
Write-Host "Step 5: How to add GitHub Secrets" -ForegroundColor Blue
Write-Host "1. Go to your GitHub repository"
Write-Host "2. Click Settings → Secrets and variables → Actions"
Write-Host "3. Click 'New repository secret'"
Write-Host "4. Add each secret with the name and value shown above"

Write-Host ""
Write-Host "Step 6: Deploy!" -ForegroundColor Blue
Write-Host "After adding the secrets:"
Write-Host "1. Commit and push your code to the main branch"
Write-Host "2. GitHub Actions will automatically deploy your functions"
Write-Host "3. Check the Actions tab in your GitHub repository to monitor progress"

Write-Host ""
Write-Host "🎉 Setup Complete!" -ForegroundColor Green
Write-Host "Your Azure Functions will be available at:"
Write-Host "https://$FUNCTION_APP_NAME.azurewebsites.net"

Write-Host ""
Write-Host "💡 Useful Commands:" -ForegroundColor Blue
Write-Host "# Check deployment status"
Write-Host "az functionapp list --resource-group $RESOURCE_GROUP"
Write-Host ""
Write-Host "# Test your function"
Write-Host "curl https://$FUNCTION_APP_NAME.azurewebsites.net/api/Hello_World"
Write-Host ""
Write-Host "# View application logs"
Write-Host "az functionapp logs tail --name $FUNCTION_APP_NAME --resource-group $RESOURCE_GROUP"

Write-Host ""
Write-Host "Press any key to continue..."
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")