# ☕ Coffee API - Azure Functions Deployment

This project contains a **dual .NET configuration** Azure Functions Coffee API with SQL Database integration:
- **Local Development**: .NET 9.0 (latest features and performance)
- **Azure Cloud**: .NET 8.0 (stable cloud compatibility)

## 🚀 Quick Start

### Local Development (.NET 9.0)
```bash
dotnet build
func start --port 7071
```

### Azure Deployment (.NET 8.0)
```powershell
.\deploy-azure-clean.ps1
```

## 🔧 Setup Instructions

### 1. Configuration Setup
Copy the template and add your credentials:
```bash
cp local.settings.json.template local.settings.json
```

Edit `local.settings.json` with your database credentials:
```json
{
  "Values": {
    "SqlConnectionString": "Server=YOUR_SERVER.database.windows.net;Database=YOUR_DATABASE;User Id=YOUR_USERNAME;Password=YOUR_PASSWORD;"
  }
}
```

### 2. Dual .NET Framework Setup
The project automatically switches between:
- **Local**: .NET 9.0 (when `AZURE_DEPLOYMENT` is not set)
- **Cloud**: .NET 8.0 (when `AZURE_DEPLOYMENT=true`)

This ensures you get the latest .NET features locally while maintaining Azure compatibility.

## 🔐 Security Features

- ✅ `local.settings.json` excluded from Git (contains sensitive data)
- ✅ Template provided for easy setup (`local.settings.json.template`)
- ✅ Connection strings stored securely in Azure App Settings
- ✅ Automatic environment switching for deployments

## 🏗️ Architecture

- **Azure Functions** (Flex Consumption Plan) - Serverless compute for API endpoints
- **Azure SQL Database** - Data persistence for coffee transactions
- **Application Insights** - Monitoring and telemetry
- **Azure Storage Account** - Function app storage and deployment artifacts
- **GitHub Actions** - CI/CD pipeline for automated deployment

## 🚀 API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/hello` | Hello World endpoint |
| GET | `/api/coffee/names` | Get list of available coffee types |
| POST | `/api/coffee/transactions` | Insert a new coffee transaction |
| GET | `/api/coffee/transactions/count` | Get total number of transactions |

## 📋 Prerequisites

1. **Azure Account** with active subscription
2. **Azure CLI** installed and configured
3. **.NET 9 SDK** installed
4. **Git** for version control
5. **PowerShell** (Windows) or **Bash** (Linux/macOS)

## 🔧 Local Development Setup

1. **Clone the repository:**
   ```bash
   git clone <your-repo-url>
   cd Azure_Demo-1
   ```

2. **Install dependencies:**
   ```bash
   dotnet restore
   ```

3. **Configure local settings:**
   - Update `local.settings.json` with your database connection string
   - Ensure the connection string points to your Azure SQL Database

4. **Run locally:**
   ```bash
   func start
   ```

## ☁️ Azure Deployment

### Option 1: PowerShell Deployment (Windows)

```powershell
# Make the script executable
Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser

# Run the deployment script
./deploy.ps1
```

### Option 2: Bash Deployment (Linux/macOS)

```bash
# Make the script executable
chmod +x deploy.sh

# Run the deployment script
./deploy.sh
```

### Option 3: Manual Azure CLI Deployment

1. **Login to Azure:**
   ```bash
   az login
   ```

2. **Create Resource Group:**
   ```bash
   az group create --name coffee-api-rg --location westeurope
   ```

3. **Deploy Infrastructure:**
   ```bash
   az deployment group create \
     --resource-group coffee-api-rg \
     --template-file ./infra/main.bicep \
     --parameters ./infra/main.parameters.json \
     --name coffee-api-deployment
   ```

4. **Build and Deploy Function App:**
   ```bash
   dotnet publish --configuration Release --output ./publish
   cd publish && zip -r ../publish.zip . && cd ..
   
   az functionapp deployment source config-zip \
     --resource-group coffee-api-rg \
     --name coffee-api-functions-app \
     --src publish.zip
   ```

## 🔄 GitHub Actions CI/CD

### Setup GitHub Secrets

Add the following secrets to your GitHub repository:

1. **AZURE_CREDENTIALS** - Service Principal JSON:
   ```json
   {
     "clientId": "<client-id>",
     "clientSecret": "<client-secret>",
     "subscriptionId": "<subscription-id>",
     "tenantId": "<tenant-id>"
   }
   ```

2. **AZURE_FUNCTIONAPP_PUBLISH_PROFILE** - Download from Azure Portal
3. **AZURE_RESOURCE_GROUP** - `coffee-api-rg`
4. **SQL_CONNECTION_STRING** - Your SQL Server connection string
5. **SQL_CONNECTION_STRING_AAD** - Your Azure AD SQL connection string

### Create Service Principal

```bash
az ad sp create-for-rbac \
  --name "coffee-api-github-actions" \
  --role contributor \
  --scopes /subscriptions/<subscription-id>/resourceGroups/coffee-api-rg \
  --sdk-auth
```

### Deployment Workflow

The GitHub Actions workflow (`.github/workflows/deploy-azure-functions.yml`) will:

1. ✅ Build the .NET application
2. ✅ Deploy infrastructure using Bicep
3. ✅ Deploy function app code
4. ✅ Configure application settings
5. ✅ Run health checks

## 🔐 Configuration Management

### Environment Variables (Azure Function App Settings)

| Setting | Description |
|---------|-------------|
| `SqlConnectionString` | SQL Server connection string with SQL authentication |
| `SqlConnectionStringAAD` | SQL Server connection string with Azure AD authentication |
| `FUNCTIONS_WORKER_RUNTIME` | Set to `dotnet-isolated` |
| `FUNCTIONS_EXTENSION_VERSION` | Set to `~4` |
| `APPLICATIONINSIGHTS_CONNECTION_STRING` | Application Insights connection string |

### Security Best Practices

- ✅ HTTPS Only enabled
- ✅ TLS 1.2 minimum
- ✅ FTP disabled
- ✅ System-assigned managed identity
- ✅ Storage authentication via managed identity
- ✅ Connection strings stored securely

## 📊 Monitoring & Observability

### Application Insights

- **Performance monitoring** - Track response times and throughput
- **Exception tracking** - Monitor errors and failures
- **Dependency tracking** - SQL Database calls and external services
- **Custom telemetry** - Business metrics and events

### Health Checks

The API includes a health check endpoint at `/api/health` for monitoring.

## 🧪 Testing

### Local Testing with VS Code REST Client

Use the `Test/test.http` file to test all endpoints:

```http
### Hello World
GET http://localhost:7071/api/hello

### Get Coffee Names
GET http://localhost:7071/api/coffee/names

### Insert Transaction
POST http://localhost:7071/api/coffee/transactions
Content-Type: application/json

{
  "CoffeeName": "Espresso",
  "CashType": "Card",
  "Card": "Visa",
  "Money": 2.50
}

### Get Transaction Count
GET http://localhost:7071/api/coffee/transactions/count
```

### Production Testing

Replace `localhost:7071` with your Azure Function App URL:
```
https://coffee-api-functions-app.azurewebsites.net
```

## 📝 Database Schema

### CoffeeTransaction Table

```sql
CREATE TABLE [dbo].[Transactions] (
    [ID] uniqueidentifier PRIMARY KEY DEFAULT NEWID(),
    [DateTime] datetime2 NOT NULL DEFAULT GETDATE(),
    [CashType] nvarchar(50) NULL,
    [Card] nvarchar(50) NULL,
    [Money] decimal(10,2) NULL,
    [CoffeeName] nvarchar(100) NULL
);
```

## 🛠️ Troubleshooting

### Common Issues

1. **Build Failures:**
   - Ensure .NET 9 SDK is installed
   - Check for missing package references

2. **Deployment Failures:**
   - Verify Azure CLI login status
   - Check resource group permissions
   - Validate Bicep template syntax

3. **Database Connection Issues:**
   - Verify firewall rules allow Azure services
   - Check connection string format
   - Ensure SQL authentication credentials are correct

4. **Function App Runtime Issues:**
   - Check Application Insights logs
   - Verify environment variables are set
   - Review function app logs in Azure Portal

### Useful Commands

```bash
# Check Azure CLI version
az --version

# List Azure subscriptions
az account list --output table

# Check function app status
az functionapp show --name coffee-api-functions-app --resource-group coffee-api-rg

# View function app logs
az functionapp log tail --name coffee-api-functions-app --resource-group coffee-api-rg

# Test function locally
func start --verbose
```

## 📚 Resources

- [Azure Functions Documentation](https://learn.microsoft.com/en-us/azure/azure-functions/)
- [Bicep Documentation](https://learn.microsoft.com/en-us/azure/azure-resource-manager/bicep/)
- [.NET 9 Documentation](https://learn.microsoft.com/en-us/dotnet/)
- [Azure SQL Database Documentation](https://learn.microsoft.com/en-us/azure/azure-sql/)

## 🎯 Next Steps

- [ ] Add authentication with Azure AD
- [ ] Implement rate limiting
- [ ] Add comprehensive unit tests
- [ ] Set up monitoring alerts
- [ ] Add API versioning
- [ ] Implement caching with Redis
- [ ] Add comprehensive logging

---

🎉 **Happy Coding!** Your Coffee API is now cloud-ready! ☕