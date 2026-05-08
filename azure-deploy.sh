#!/bin/bash
# =============================================================
#  EventEase – Phase 1 Azure Deployment Script (Bash / Linux)
#  Provisions: Resource Group, App Service Plan, Web App,
#              Azure SQL Server + Database, App Settings
# =============================================================

set -e

# ── Configuration – edit these before running ───────────────
RESOURCE_GROUP="eventease-rg"
LOCATION="southafricanorth"
APP_SERVICE_PLAN="eventease-plan"
WEBAPP_NAME="eventease-webapp"
SQL_SERVER_NAME="eventease-sqlserver"
SQL_DATABASE="EventEaseDB"
SQL_ADMIN_USER="eventeaseadmin"
SQL_ADMIN_PASS="EventEase@2025!"   # Change before running!

echo ""
echo "=== EventEase Azure Deployment ==="

# 1. Resource Group
echo "[1/6] Creating Resource Group: $RESOURCE_GROUP..."
az group create --name "$RESOURCE_GROUP" --location "$LOCATION" --output none
echo "      Done."

# 2. App Service Plan
echo "[2/6] Creating App Service Plan: $APP_SERVICE_PLAN (B1, Linux)..."
az appservice plan create \
    --name "$APP_SERVICE_PLAN" \
    --resource-group "$RESOURCE_GROUP" \
    --sku B1 \
    --is-linux \
    --output none
echo "      Done."

# 3. Web App
echo "[3/6] Creating Web App: $WEBAPP_NAME..."
az webapp create \
    --name "$WEBAPP_NAME" \
    --resource-group "$RESOURCE_GROUP" \
    --plan "$APP_SERVICE_PLAN" \
    --runtime "DOTNETCORE:8.0" \
    --output none
echo "      Done."

# 4. Azure SQL Server
echo "[4/6] Creating Azure SQL Server: $SQL_SERVER_NAME..."
az sql server create \
    --name "$SQL_SERVER_NAME" \
    --resource-group "$RESOURCE_GROUP" \
    --location "$LOCATION" \
    --admin-user "$SQL_ADMIN_USER" \
    --admin-password "$SQL_ADMIN_PASS" \
    --output none

az sql server firewall-rule create \
    --resource-group "$RESOURCE_GROUP" \
    --server "$SQL_SERVER_NAME" \
    --name "AllowAzureServices" \
    --start-ip-address 0.0.0.0 \
    --end-ip-address 0.0.0.0 \
    --output none
echo "      Done."

# 5. Azure SQL Database
echo "[5/6] Creating SQL Database: $SQL_DATABASE (Basic)..."
az sql db create \
    --name "$SQL_DATABASE" \
    --resource-group "$RESOURCE_GROUP" \
    --server "$SQL_SERVER_NAME" \
    --edition Basic \
    --backup-storage-redundancy Geo \
    --output none
echo "      Done."

# 6. Configure connection string on Web App
echo "[6/6] Configuring Web App connection string..."
CONN_STR="Server=tcp:${SQL_SERVER_NAME}.database.windows.net,1433;Initial Catalog=${SQL_DATABASE};Persist Security Info=False;User ID=${SQL_ADMIN_USER};Password=${SQL_ADMIN_PASS};MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"

az webapp config connection-string set \
    --name "$WEBAPP_NAME" \
    --resource-group "$RESOURCE_GROUP" \
    --settings AzureSqlConnection="$CONN_STR" \
    --connection-string-type SQLAzure \
    --output none
echo "      Done."

echo ""
echo "============================================"
echo " Deployment complete!"
echo " Web App URL : https://${WEBAPP_NAME}.azurewebsites.net"
echo " SQL Server  : ${SQL_SERVER_NAME}.database.windows.net"
echo " Database    : ${SQL_DATABASE}"
echo "============================================"
echo ""
echo "NEXT STEPS:"
echo "  1. dotnet publish -c Release -o ./publish"
echo "  2. az webapp deploy --name $WEBAPP_NAME --resource-group $RESOURCE_GROUP --src-path ./publish"
echo "  Or configure GitHub Actions CI/CD via .github/workflows/azure-deploy.yml"
