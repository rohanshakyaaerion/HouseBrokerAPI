# HouseBrokerApplication

This repository contains the HouseBroker application (API, application layer, infrastructure) and unit tests.

## Prerequisites

- .NET 10 SDK installed: https://dotnet.microsoft.com/
- A SQL Server instance (SQL Server, SQL Express, or LocalDB).
- (Optional) Entity Framework CLI: `dotnet tool install --global dotnet-ef`

## Configuration

1. Update the database connection string in `HouseBrokerApplication.API/appsettings.json` under `ConnectionStrings:DefaultConnection`. Example LocalDB connection string:

   `Server=(localdb)\\mssqllocaldb;Database=HouseBrokerDb;User=test_user;Password=test_password;Trusted_Connection=True;MultipleActiveResultSets=true`

2. Configure JWT settings in `HouseBrokerApplication.API/appsettings.json` (values required for authentication):

   ```json
   "Jwt": {
     "Issuer": "your-issuer",
     "Audience": "your-audience",
     "Key": "a-very-long-secret-key"
   }
   ```

## Database setup and seeding

The application will automatically apply EF Core migrations and seed initial data on startup via `DataSeeder.SeedAsync`:

- Commission settings (three tiers) will be seeded if none exist.
- Default users and roles will be created:
  - `broker1@example.com` / `P@ssword1` (Broker)
  - `broker2@example.com` / `P@ssword1` (Broker)
  - `seeker1@example.com` / `P@ssword1` (Seeker)
  - `seeker2@example.com` / `P@ssword1` (Seeker)

To apply migrations manually (optional):

1. Ensure the `dotnet-ef` tool is available: `dotnet tool install --global dotnet-ef`.
2. From the repository root, run:

   `dotnet ef database update --project HouseBrokerApplication.Infrastructure --startup-project HouseBrokerApplication.API`

Note: The `--project` should point to the project that contains the `AppDbContext` (Infrastructure) and `--startup-project` should point to the API project.

## Running the application

From the repository root you can run the API project:

`dotnet run --project HouseBrokerApplication.API`

When running in the Development environment Swagger UI is available at `https://localhost:{port}/swagger`.

The app will attempt to migrate the database and seed initial data during startup.

## Running tests

Run all unit tests from the repository root with:

`dotnet test`

## Notes and troubleshooting

- If the app cannot connect to the database, verify the `DefaultConnection` value and ensure the database server is reachable.
- If you need to reset the database during development, you can drop the database and restart the app; migrations and seeding will recreate it.
