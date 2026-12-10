# .NET Clean Architecture API

[![.NET CI](https://github.com/Sivakumar0201/dotnet-clean-architecture-api/actions/workflows/dotnet-ci.yml/badge.svg)](https://github.com/Sivakumar0201/dotnet-clean-architecture-api/actions/workflows/dotnet-ci.yml)

A portfolio demonstration project for a Work Items Management API, built with ASP.NET Core 10, Entity Framework Core, SQLite, and xUnit.

> This is an original demonstration project. It does not contain proprietary employer or client code.

## Architecture

```text
src/
  WorkItems.Api/             HTTP endpoints, configuration, dependency injection
  WorkItems.Application/     Use cases, DTOs, validation, abstractions
  WorkItems.Domain/          Domain entities
  WorkItems.Infrastructure/  EF Core persistence
tests/
  WorkItems.UnitTests/
```

The API project is the composition root. Application depends on Domain; Infrastructure implements Application abstractions.

## Requirements

- .NET 10 SDK
- Visual Studio 2026, Visual Studio Code, or another .NET-compatible IDE

## Run locally

From this directory:

```bash
dotnet restore
dotnet test
dotnet run --project src/WorkItems.Api
```

Open the URL printed by `dotnet run`, then visit `/swagger` if Swagger is enabled in the current environment.

## Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/workitems` | List work items |
| GET | `/api/workitems/{id}` | Get one work item |
| POST | `/api/workitems` | Create a work item |
| PUT | `/api/workitems/{id}` | Update a work item |
| DELETE | `/api/workitems/{id}` | Delete a work item |
| GET | `/health` | Health check |

Example request:

```json
{
  "title": "Prepare architecture review",
  "description": "Review API boundaries and deployment approach"
}
```

## Design decisions

- Domain entities do not depend on infrastructure or web frameworks.
- Application services define the use cases and persistence abstraction.
- Infrastructure contains EF Core implementation details.
- API controllers translate HTTP requests into application calls.
- DTOs prevent persistence entities from becoming the public API contract.

## Production hardening roadmap

Before production use, add authentication and authorization, pagination and filtering, structured logging and tracing, database migrations, secrets management, rate limiting, integration tests, and deployment configuration.

## CI

GitHub Actions restores, builds, and tests the solution on pushes and pull requests to `main`.
