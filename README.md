# Device Management Challenge

This repository contains a `.NET 10` device management API built with tactical DDD, CQRS, PostgreSQL, EF Core migrations, Docker Compose, xUnit, and `ArchUnitNET`.

## Solution Structure
- `src/DeviceManagementChallenge.Api`: minimal API endpoints, OpenAPI, exception handling, startup composition, migration trigger.
- `src/DeviceManagementChallenge.Application`: commands, queries, handlers, DTOs, and persistence ports.
- `src/DeviceManagementChallenge.Domain`: device aggregate and domain invariants.
- `src/DeviceManagementChallenge.Infrastructure`: EF Core, PostgreSQL adapters, and migrations.
- `tests/DeviceManagementChallenge.Tests.Unit`: domain and application tests using hand-written fakes.
- `tests/DeviceManagementChallenge.Tests.Integration`: PostgreSQL-backed API and repository integration tests.
- `tests/DeviceManagementChallenge.Tests.Architecture`: architecture rules with `ArchUnitNET`.

## Requirements
- `.NET SDK 10`
- Docker Desktop with `docker compose`

## Run Locally
1. Copy `.env.example` to `.env` if you want to override defaults.
2. Start PostgreSQL:

```bash
docker compose up -d postgres
```

3. Run the API:

```bash
dotnet run --project src/DeviceManagementChallenge.Api/DeviceManagementChallenge.Api.csproj
```

The API uses committed EF Core migrations.
In `Development`, this is enabled by `Database:ApplyMigrationsOnStartup=true`.
In the default configuration, startup migrations are disabled unless explicitly enabled.

## Run With Docker Compose
```bash
docker compose up --build
```

Services:
- API: `http://localhost:8080`
- Swagger UI: `http://localhost:8080/swagger`
- OpenAPI JSON: `http://localhost:8080/openapi/v1.json`
- Health check: `http://localhost:8080/health`
- PostgreSQL: `localhost:5432`

## API Summary
- `POST /devices`
- `GET /devices/{id}`
- `GET /devices?brand=&state=`
- `PUT /devices/{id}`
- `PATCH /devices/{id}`
- `DELETE /devices/{id}`

### Example Create Request
```json
{
  "name": "iPhone 15",
  "brand": "Apple",
  "state": "Available"
}
```

### Example Patch Request
```json
{
  "brand": "Apple Pro",
  "state": "Inactive"
}
```

## Tests
Run all tests:

```bash
dotnet test DeviceManagementChallenge.slnx
```

Test coverage focus:
- Domain invariants for update and delete rules
- CQRS command and query handlers
- PostgreSQL-backed API and repository integration flows
- Architecture boundaries for DDD and CQRS separation

## Documentation
- Specification: `docs/spec.md`
- Architecture and diagrams: `docs/architecture.md`
- Growth roadmap: `docs/growth-roadmap.md`

### Viewing Mermaid Diagrams
Mermaid diagrams in the Markdown docs can be viewed using:
- GitHub or GitLab Markdown rendering
- VS Code Markdown preview with Mermaid enabled
- The [Mermaid Live Editor](https://mermaid.live/)

## Notes And Future Improvements
- Add pagination and sorting for `GET /devices`.
- Add richer validation and standardized error codes.
- Add CI automation for build, tests, and container smoke checks.

