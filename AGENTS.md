# AGENTS.md

This file provides guidance to Codex (Codex.ai/code) when working with code in this repository.

## Build and Run
- **Build:** `dotnet build`
- **Run:** `dotnet run --project SBRS.API`
- **Migrations:** Uses Entity Framework Core with Npgsql (PostgreSQL). Run migrations via `dotnet ef` inside the `SBRS.Infrastructure` project or from the root pointing to `SBRS.API` as the startup project.

## Architecture
This project follows a **Clean Architecture** (Onion Architecture) pattern:

- **SBRS.Domain**: Core entities and abstractions. Contains no dependencies on other projects.
- **SBRS.Application**: Contains business logic, MediatR handlers, and interfaces. Depends only on `SBRS.Domain`.
- **SBRS.Infrastructure**: Contains implementation of data access (EF Core), authentication (JWT), and external services. Depends on `SBRS.Application`.
- **SBRS** (API): Web API entry point. Depends on `SBRS.Application` and `SBRS.Infrastructure`.

## Development Conventions
- **C# / .NET 10.0:** The project uses modern C# features and .NET 10.
- **DI:** Dependency Injection is handled via `Microsoft.Extensions.DependencyInjection`. Check `SBRS` or `SBRS.Infrastructure` for dependency registration (usually via extension methods).
- **MediatR:** Used for command/query pattern within the `Application` layer.
- **CORS:** Configured in `Program.cs`. Ensure any new origins are added to the `Cors:AllowedOrigins` configuration section.

## Mandatory first step
Before doing ANY task, including small tasks and follow-up prompts, load the
`token-saver` skill using the skill tool and follow its rules.
Do not start reading files, searching, or writing code before loading it.

## API status code standard

This standard is mandatory for every existing and future endpoint.

### Success codes
| Operation | Code | Response body |
|---|---|---|
| Get by id | 200 OK | the resource |
| Get all / list / filter / search (GET or POST) | 200 OK | list or page; empty result is 200 with [], never 404 |
| Create / Add (including subscribe and assign) | 201 Created | the created resource, with a Location header when a GetById exists |
| Update (full or partial) | 200 OK | the updated resource |
| Bulk upsert (e.g. attendance) | 200 OK | the resulting data |
| Delete (soft or hard) | 204 No Content | none |
| Deactivate / Activate | 204 No Content | none |
| Other actions (complete, reset password, logout) | 204 if nothing is returned, 200 if data is returned | |
| Login / refresh token | 200 OK | tokens and user (not 201, even though it is POST) |

### Error codes (all returned as ProblemDetails)
| Case | Code |
|---|---|
| Validation failure, malformed request, domain rule violation | 400 |
| Missing, invalid or expired access or refresh token, wrong credentials | 401 |
| Authenticated but role or scope not allowed | 403 |
| Resource or referenced entity not found, or soft-deleted and hidden from reads | 404 |
| Duplicate value, already active/inactive, blocked because of dependent records, database unique or foreign key violation | 409 |
| Unhandled error | 500 (no internal details in the response) |