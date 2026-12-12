# KalaaBook Backend

Booking platform connecting customers with nail, mehendi, makeup, hair/salon, and bridal artists in India (launching in Nadiad, Gujarat).

## Tech Stack
- ASP.NET Core Web API (.NET 10, Controllers)
- Clean Architecture: `KalaaBook.Api`, `KalaaBook.Application`, `KalaaBook.Domain`, `KalaaBook.Infrastructure`
- PostgreSQL 17 + EF Core (Npgsql)
- Hangfire (PostgreSQL storage)
- Serilog, FluentValidation, OpenAPI + Scalar UI

## Local Setup
1. Install **.NET 10 SDK** (`global.json` pins `10.0.100`).
2. Copy `.env.example` to `.env` and adjust values if needed.
3. Start PostgreSQL 17 & pgAdmin:
   ```bash
   docker compose up -d
   ```
4. Apply EF Core migrations:
   ```bash
   dotnet ef database update --project src/KalaaBook.Infrastructure --startup-project src/KalaaBook.Api
   ```
5. Run the API:
   ```bash
   dotnet run --project src/KalaaBook.Api
   ```
6. Open Scalar API docs at `https://localhost:<port>/scalar/v1` (or `http://localhost:<port>/scalar/v1`).
