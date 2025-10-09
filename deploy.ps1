# Azure Functions Coffee API Deployment Script (PowerShell)
# This script deploys the Coffee API to Azure using Bicep and Azure CLI

param(
    [string]$ResourceGroup = "coffee-api-rg",
    [string]$Location = "westeurope",
    [string]$FunctionAppName = "coffee-api-functions-app"
)

$ErrorActionPreference = "Stop"

Write-Host "🚀 Starting Azure Functions Coffee API Deployment..." -ForegroundColor Green
Write-Host "Resource Group: $ResourceGroup" -ForegroundColor Cyan
Write-Host "Location: $Location" -ForegroundColor Cyan  
Write-Host "Function App: $FunctionAppName" -ForegroundColor Cyan

$DeploymentName = "coffee-api-deployment-$(Get-Date -Format 'yyyyMMdd-HHmmss')"

# Check if logged in to Azure
Write-Host "Checking Azure CLI login status..." -ForegroundColor Yellow
try {
    $null = az account show 2>$null
    Write-Host "✅ Logged in to Azure" -ForegroundColor Green
}
catch {
    Write-Host "❌ Not logged in to Azure. Please run 'az login' first." -ForegroundColor Red
    exit 1
}

# Show current subscription
Write-Host "Current Azure subscription:" -ForegroundColor Yellow
az account show --query "{name:name, id:id}" -o table

# Create resource group if it doesn't exist
Write-Host "Creating resource group if it doesn't exist..." -ForegroundColor Yellow
az group create --name $ResourceGroup --location $Location

# Deploy Bicep template
Write-Host "🔧 Deploying infrastructure using Bicep..." -ForegroundColor Blue
try {
    $DeploymentResult = az deployment group create `
        --resource-group $ResourceGroup `
        --template-file "./infra/main.bicep" `
        --parameters "./infra/main.parameters.json" `
        --name $DeploymentName `
        --query "properties.outputs" `
        -o json | ConvertFrom-Json
    
    Write-Host "✅ Infrastructure deployment successful!" -ForegroundColor Green
    Write-Host "Deployment outputs:" -ForegroundColor Cyan
    $DeploymentResult | ConvertTo-Json -Depth 10 | Write-Host
}
catch {
    Write-Host "❌ Infrastructure deployment failed!" -ForegroundColor Red
    Write-Host $_.Exception.Message -ForegroundColor Red
    exit 1
}

# Build the .NET application
Write-Host "🔨 Building .NET application..." -ForegroundColor Blue
try {
    dotnet clean
    dotnet build --configuration Release
    Write-Host "✅ Build successful!" -ForegroundColor Green
}
catch {
    Write-Host "❌ Build failed!" -ForegroundColor Red
    Write-Host $_.Exception.Message -ForegroundColor Red
    exit 1
}

# Publish the application
Write-Host "📦 Publishing application..." -ForegroundColor Blue
try {
    dotnet publish --configuration Release --output "./publish"
    Write-Host "✅ Publish successful!" -ForegroundColor Green
}
catch {
    Write-Host "❌ Publish failed!" -ForegroundColor Red
    Write-Host $_.Exception.Message -ForegroundColor Red
    exit 1
}

# Create zip file for deployment
Write-Host "📦 Creating deployment package..." -ForegroundColor Blue
try {
    if (Test-Path "publish.zip") {
        Remove-Item "publish.zip" -Force
    }
    
    Compress-Archive -Path "./publish/*" -DestinationPath "publish.zip"
    Write-Host "✅ Deployment package created!" -ForegroundColor Green
}
catch {
    Write-Host "❌ Failed to create deployment package!" -ForegroundColor Red
    Write-Host $_.Exception.Message -ForegroundColor Red
    exit 1
}

# Deploy to Azure Functions
Write-Host "🚀 Deploying to Azure Functions..." -ForegroundColor Blue
try {
    az functionapp deployment source config-zip `
        --resource-group $ResourceGroup `
        --name $FunctionAppName `
        --src "publish.zip"
    
    Write-Host "✅ Function app deployment successful!" -ForegroundColor Green
}
catch {
    Write-Host "❌ Function app deployment failed!" -ForegroundColor Red
    Write-Host $_.Exception.Message -ForegroundColor Red
    exit 1
}

# Get function app URL
Write-Host "Getting function app URL..." -ForegroundColor Yellow
$FunctionUrl = az functionapp show `
    --resource-group $ResourceGroup `
    --name $FunctionAppName `
    --query "defaultHostName" `
    -o tsv

Write-Host "🎉 Deployment Complete!" -ForegroundColor Green -BackgroundColor Black
Write-Host ""
Write-Host "Function App URL: https://$FunctionUrl" -ForegroundColor Cyan
Write-Host ""
Write-Host "API Endpoints:" -ForegroundColor Yellow
Write-Host "  - Hello World: https://$FunctionUrl/api/hello" -ForegroundColor White
Write-Host "  - Coffee Names: https://$FunctionUrl/api/coffee/names" -ForegroundColor White
Write-Host "  - Insert Transaction: https://$FunctionUrl/api/coffee/transactions (POST)" -ForegroundColor White
Write-Host "  - Transaction Count: https://$FunctionUrl/api/coffee/transactions/count" -ForegroundColor White

# Clean up
Write-Host "🧹 Cleaning up temporary files..." -ForegroundColor Yellow
if (Test-Path "publish.zip") {
    Remove-Item "publish.zip" -Force
}
if (Test-Path "publish") {
    Remove-Item "publish" -Recurse -Force
}

Write-Host "✨ Your Coffee API is now running in Azure! ✨" -ForegroundColor Green -BackgroundColor Black