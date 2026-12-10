# Campus Events Management System (CEMS)

ASP.NET Core MVC web application for managing campus events, categories, participant registrations, and role-based administration.

## Live Deployment
- **Production URL:** https://cesmapp-adheeaa7f2afh7d8.spaincentral-01.azurewebsites.net/Events
- **Hosting:** Azure App Service (Windows) + Azure SQL Database (cemsdb.database.windows.net)

## Prerequisites
- .NET SDK (matching CampusEvents.csproj)
- SQL Server / SQL Server LocalDB (for local development)
- Azure CLI (for manual deployment)

## Clone, Build, and Test
    git clone https://github.com/emanuel-132/CampusEvents.git
    cd CampusEvents
    dotnet restore
    dotnet build -c Release
    dotnet test -c Release

## Run Locally
1. Configure your local SQL Server connection string in appsettings.Development.json or User Secrets (ConnectionStrings:DefaultConnection).
2. Apply EF Core migrations: dotnet ef database update
3. Run the application: dotnet run

## Deployment
- **CI/CD:** Automated build, test, and deployment via GitHub Actions (.github/workflows/).
- **Manual Release:** Published in Release configuration and deployed to Azure App Service (cesmApp) in resource group rg-cems-ERH with ASPNETCORE_ENVIRONMENT=Production and least-privilege SQL runtime user (cems_runtime).
