# Lesson 10 - Cloud Deployment Evidence

- **Deployment Path:** Manual (Azure Portal + Azure CLI ZIP deploy)
- **Live URL:** https://cesmapp-adheeaa7f2afh7d8.spaincentral-01.azurewebsites.net/Events
- **Resource Group:** rg-cems-ERH
- **App Service:** cesmApp (ASPNETCORE_ENVIRONMENT=Production)
- **Azure SQL Server / DB:** cemsdb.database.windows.net / cesm
- **SQL Runtime Identity:** cems_runtime (db_datareader, db_datawriter)
- **Verification:** Verified HTTPS live catalog returning HTTP 200 OK in Production mode.
