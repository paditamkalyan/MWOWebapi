# MWO ASP.NET Core 10 API starter

## Prerequisites
- .NET 10 SDK
- SQL Server (local instance or Developer Edition)
- Database created with `../../database/01_mwo_schema_and_seed.sql`

## Configure secrets
From this folder:
```bash
dotnet user-secrets init
dotnet user-secrets set "Jwt:Key" "<at-least-32-byte-random-secret>"
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=.;Database=MwoDb;Trusted_Connection=True;TrustServerCertificate=True"
dotnet restore
dotnet run
```
Do not commit secrets. Seed demo login: `requester`, `technician` or `supervisor` / `ChangeMe!2026`. These are synthetic demonstration credentials; change them before any shared use.

## Important implementation notes
This is a runnable starter scaffold, not a certified production implementation. The SQL file is the source of truth for this initial schema. The sample API includes login, role claims, list/detail/create, dashboard, workflow transition and history endpoints. Complete the remaining requirements before pilot: open/reassign/edit/comment endpoints, attachment quarantine and antivirus engine, outbox dispatcher, email/Teams adapters, scheduled jobs, robust atomic number allocation, full rowversion DTO round-trip, tests, exports, rate limiting and security review.
