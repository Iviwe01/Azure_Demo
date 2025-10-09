# Azure Deployment Script with .NET 8.0 targeting
# This script ensures .NET 8.0 is used for Azure deployment while keeping .NET 9.0 for local development

param(
    [Parameter(Mandatory=$false)]
    [string]$FunctionAppName = "coffee-api-functions-app",
    
    [Parameter(Mandatory=$false)]
    [string]$ResourceGroup = "coffee-api-rg"
)

Write-Host "Starting Azure Functions deployment..." -ForegroundColor Green
Write-Host "Using .NET 8.0 for Azure compatibility" -ForegroundColor Yellow

# Set environment variable to trigger .NET 8.0 targeting
$env:AZURE_DEPLOYMENT = "true"

try {
    # Clean and build with Azure targeting
    Write-Host "Cleaning project..." -ForegroundColor Cyan
    dotnet clean --configuration Release
    
    Write-Host "Restoring packages for .NET 8.0..." -ForegroundColor Cyan
    dotnet restore
    
    Write-Host "Building project with .NET 8.0 for Azure..." -ForegroundColor Cyan
    dotnet build --configuration Release
    
    if ($LASTEXITCODE -ne 0) {
        throw "Build failed"
    }
    
    # Deploy to Azure
    Write-Host "Deploying to Azure Functions..." -ForegroundColor Cyan
    func azure functionapp publish $FunctionAppName
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host "Deployment completed successfully!" -ForegroundColor Green
        Write-Host "Your functions are available at: https://$FunctionAppName.azurewebsites.net" -ForegroundColor Green
        
        # Test a simple endpoint
        Write-Host "Testing Hello World endpoint..." -ForegroundColor Cyan
        try {
            $response = Invoke-RestMethod -Uri "https://$FunctionAppName.azurewebsites.net/api/hello_world" -Method Get
            Write-Host "Test successful: $response" -ForegroundColor Green
        }
        catch {
            Write-Host "Test failed, but deployment completed. Functions may need time to warm up." -ForegroundColor Yellow
        }
    }
    else {
        throw "Deployment failed"
    }
}
catch {
    Write-Host "Deployment failed: $_" -ForegroundColor Red
    exit 1
}
finally {
    # Clean up environment variable
    Remove-Item Env:AZURE_DEPLOYMENT -ErrorAction SilentlyContinue
    Write-Host "Environment reset for local development (.NET 9.0)" -ForegroundColor Cyan
}