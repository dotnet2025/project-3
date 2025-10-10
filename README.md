# Catalog Service

This repository contains the backend service for the Catalog application.

## Project Structure

The solution is organized into four projects following N-Tier architecture principles:

- `src/Catalog.Api`: ASP.NET Core Web API (Presentation Layer)
- `src/Catalog.Application`: Services, DTOs, and Business Logic (Application Layer)
- `src/Catalog.Domain`: Core Entities (Domain Layer)
- `src/Catalog.Infrastructure`: Data Persistence and other Infrastructure concerns (Infrastructure Layer)

## Getting Started

1.  **Install SDK**: Ensure you have the .NET 9 SDK installed.
2.  **Configure Connection String**: The connection string is stored in `src/Catalog.Api/appsettings.json`. For local development, it is strongly recommended to use the .NET user secrets manager to avoid storing sensitive credentials in source control.

    From the `src/Catalog.Api` directory, run the following command, replacing the placeholders with your local database credentials:
    ```sh
    dotnet user-secrets set "ConnectionStrings:Default" "Server=YOUR_SERVER;Database=CatalogDb;User Id=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=True"
    ```
3.  **Run the Application**: Run the application from the `src/Catalog.Api` directory:
    ```sh
    dotnet run
    ```
    The API will be available at `https://localhost:7272` and `http://localhost:5235`. The Swagger UI is available at `https://localhost:7272/swagger`.