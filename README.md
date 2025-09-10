# ASP.NET Core User-Groups Project

This sample project implements:
- Code-first EF Core models for Users, Groups, Permissions (many-to-many)
- ASP.NET Core Web API for user management (Add, Remove, Update, Get)
- Endpoints for user count and users-per-group
- A simple Web UI (static HTML + JS) that consumes the Web API
- Unit test and integration test project skeletons

## Requirements

- .NET 7 SDK or above installed
- `dotnet` CLI available

## How to run locally

1. From the repository root, navigate to `src/Api`:
   ```bash
   cd src/Api
   dotnet restore
   dotnet build
   dotnet run
   ```
   The API uses SQLite by default (file `app.db` created in the Api folder). Swagger is available at `https://localhost:5001/swagger` (or the port printed by `dotnet run`).

2. Open the simple UI:
   - Open `src/WebUI/index.html` in a browser. It will call the API endpoints (ensure the API is running).

3. To run tests:
   ```bash
   cd tests/UnitTests
   dotnet test
   cd ../../tests/IntegrationTests
   dotnet test
   ```

## Notes

- This is a concise, example project. For production favorites, add authentication, validation, migrations, Dockerfile, CI, and improved front-end.

