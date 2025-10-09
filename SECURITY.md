# 🔒 Security Best Practices for Azure Functions Coffee API

## Connection String Security

### ❌ What NOT to do:
- Never commit connection strings with passwords to version control
- Never hardcode connection strings in source code files
- Never include sensitive data in Bicep parameter files that get committed

### ✅ What TO do:

#### For Local Development:
1. Use `local.settings.json` (already in .gitignore)
2. Store your actual connection strings there safely

#### For Azure Deployment:
1. Use Azure App Settings/Environment Variables
2. Pass connection strings as secure parameters during deployment
3. Use Azure Key Vault for production environments
4. Keep production parameter files (*.parameters.prod.json) local and never commit them

#### For Bicep Template Parameters:
1. Always use placeholder values in committed parameter files
2. Create separate production parameter files locally for actual deployments
3. Pass sensitive parameters via GitHub Secrets in CI/CD pipelines

#### For GitHub Actions:
1. Store connection strings as GitHub Secrets
2. Reference them as `${{ secrets.SECRET_NAME }}`

## Environment Variables Setup

### Required Environment Variables:
- `SqlConnectionString`: SQL Server connection string with SQL authentication
- `SqlConnectionStringAAD`: SQL Server connection string with Azure AD authentication

### Setting up GitHub Secrets:
1. Go to your repository Settings → Secrets and variables → Actions
2. Add these secrets:
   - `SQL_CONNECTION_STRING`: Your full SQL connection string
   - `SQL_CONNECTION_STRING_AAD`: Your Azure AD connection string
   - `AZURE_CREDENTIALS`: Azure service principal credentials

### Azure Key Vault (Recommended for Production):
```bicep
// Reference secrets from Key Vault in your Bicep template
@secure()
param sqlConnectionString string = '@Microsoft.KeyVault(VaultName=mykeyvault;SecretName=SqlConnectionString)'
```

## Quick Fix Checklist:
- [x] Removed hardcoded passwords from TransactionRepository.cs
- [x] Replaced hardcoded connection string in main.parameters.json with placeholder
- [x] Replaced Azure AD connection string in main.parameters.json with placeholder
- [x] Ensured local.settings.json is in .gitignore
- [x] Added .env files to .gitignore
- [x] Added production parameter files to .gitignore
- [x] Created .env.example with template
- [x] Updated security documentation

## Next Steps:
1. Update your GitHub repository secrets with actual connection strings
2. Consider migrating to Azure Key Vault for production
3. Review all deployment scripts to ensure no credentials are exposed
4. Test deployment with secure parameter passing