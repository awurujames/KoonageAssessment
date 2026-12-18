# Koonage Service Request Management Platform

Simple ASP.NET Core API for customer service requests and administrator workflow management.

## Roles

- `Customer`: creates and views their own active requests.
- `SupportAdmin`: views active requests assigned to them and updates their status.
- `Admin`: views all requests, assigns requests, changes status, and soft-deletes requests.

## Run locally

```powershell
dotnet restore
dotnet run --project .\Koonage.Api\Koonage.Api.csproj
```

The SQLite database is created as `koonage.db`. The development Admin is seeded from configuration. Replace the development JWT key and seed password before deployment.

OpenAPI JSON is available at `/swagger/v1/swagger.json` in Development. Interactive Swagger UI is available at `/swagger`. See [docs/API.md](docs/API.md) for endpoint usage.

Architecture, ERD, security, dependency review, and AI usage notes are in the `docs` folder.

## Tests

```powershell
dotnet test
```

The application is a simple modular monolith. JWT claims contain user ID, email, and role. `RequestLog` stores email snapshots. All entities use `IsDeleted`; EF Core global filters hide deleted rows by default.
