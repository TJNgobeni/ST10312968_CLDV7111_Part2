<#
.SYNOPSIS
    EventEase – Phase 1 Azure Deployment Script (PowerShell)
    Provisions: Resource Group, App Service Plan, Web App, Azure SQL Server + Database
    Run once to set up the full cloud infrastructure.

.PREREQUISITES
    - Azure CLI installed and logged in: az login
    - .NET 8 SDK installed

.USAGE
    .\azure-deploy.ps1
    Or supply overrides:
    .\azure-deploy.ps1 -ResourceGroup "myRG" -Location "southafricanorth"
#>

param(
    [string]$ResourceGroup   = "eventease-rg",
    [string]$Location        = "southafricanorth",
    [string]$AppServicePlan  = "eventease-plan",
    [string]$WebAppName      = "eventease-webapp",
    [string]$SqlServerName   = "eventease-sqlserver",
    [string]$SqlDatabase     = "EventEaseDB",
    [string]$SqlAdminUser    = "eventeaseadmin",
    [string]$SqlAdminPass    = "EventEase@2025!"   # Change before running!
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

Write-Host "`n=== EventEase Azure Deployment ===" -ForegroundColor Cyan

# ── 1. Resource Group ─────────────────────────────────────
Write-Host "`n[1/6] Creating Resource Group: $ResourceGroup..." -ForegroundColor Yellow
az group create --name $ResourceGroup --location $Location | Out-Null
Write-Host "      Resource Group ready." -ForegroundColor Green

# ── 2. App Service Plan ───────────────────────────────────
Write-Host "`n[2/6] Creating App Service Plan: $AppServicePlan (B1)..." -ForegroundColor Yellow
az appservice plan create `
    --name $AppServicePlan `
    --resource-group $ResourceGroup `
    --sku B1 `
    --is-linux | Out-Null
Write-Host "      App Service Plan ready." -ForegroundColor Green

# ── 3. Web App ────────────────────────────────────────────
Write-Host "`n[3/6] Creating Web App: $WebAppName..." -ForegroundColor Yellow
az webapp create `
    --name $WebAppName `
    --resource-group $ResourceGroup `
    --plan $AppServicePlan `
    --runtime "DOTNETCORE:8.0" | Out-Null
Write-Host "      Web App ready." -ForegroundColor Green

# ── 4. Azure SQL Server ───────────────────────────────────
Write-Host "`n[4/6] Creating Azure SQL Server: $SqlServerName..." -ForegroundColor Yellow
az sql server create `
    --name $SqlServerName `
    --resource-group $ResourceGroup `
    --location $Location `
    --admin-user $SqlAdminUser `
    --admin-password $SqlAdminPass | Out-Null

# Allow Azure services to access the SQL server
az sql server firewall-rule create `
    --resource-group $ResourceGroup `
    --server $SqlServerName `
    --name "AllowAzureServices" `
    --start-ip-address 0.0.0.0 `
    --end-ip-address 0.0.0.0 | Out-Null
Write-Host "      SQL Server ready." -ForegroundColor Green

# ── 5. Azure SQL Database ─────────────────────────────────
Write-Host "`n[5/6] Creating SQL Database: $SqlDatabase (Basic SKU)..." -ForegroundColor Yellow
az sql db create `
    --name $SqlDatabase `
    --resource-group $ResourceGroup `
    --server $SqlServerName `
    --edition Basic `
    --backup-storage-redundancy Geo | Out-Null
Write-Host "      SQL Database ready." -ForegroundColor Green

# ── 6. Configure Connection String on Web App ─────────────
Write-Host "`n[6/6] Configuring Web App connection string..." -ForegroundColor Yellow
$connStr = "Server=tcp:$SqlServerName.database.windows.net,1433;Initial Catalog=$SqlDatabase;Persist Security Info=False;User ID=$SqlAdminUser;Password=$SqlAdminPass;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"

az webapp config connection-string set `
    --name $WebAppName `
    --resource-group $ResourceGroup `
    --settings AzureSqlConnection=$connStr `
    --connection-string-type SQLAzure | Out-Null
Write-Host "      Connection string configured." -ForegroundColor Green

# ── Summary ───────────────────────────────────────────────
$webAppUrl = "https://$WebAppName.azurewebsites.net"
Write-Host "`n============================================" -ForegroundColor Cyan
Write-Host " Deployment complete!" -ForegroundColor Green
Write-Host " Web App URL  : $webAppUrl" -ForegroundColor White
Write-Host " SQL Server   : $SqlServerName.database.windows.net" -ForegroundColor White
Write-Host " Database     : $SqlDatabase" -ForegroundColor White
Write-Host "============================================`n" -ForegroundColor Cyan
Write-Host "NEXT STEPS:" -ForegroundColor Yellow
Write-Host "  1. Publish the app:  dotnet publish -c Release -o ./publish" -ForegroundColor White
Write-Host "  2. Deploy zip:       az webapp deploy --name $WebAppName --resource-group $ResourceGroup --src-path ./publish" -ForegroundColor White
Write-Host "  3. Or set up GitHub Actions CI/CD using the workflow in .github/workflows/" -ForegroundColor White
