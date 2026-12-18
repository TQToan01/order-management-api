# Order Management API

A .NET 8 REST API for managing products and customer orders, built with Clean Architecture.
It persists to PostgreSQL (EF Core), caches product listings in Redis, and prevents overselling with
optimistic concurrency on product stock.

## Architecture

```mermaid
flowchart LR
    Client -->|HTTP /api/v1| Api
    subgraph src
        Api[OrderManagement.Api] --> Application[OrderManagement.Application]
        Api --> Infrastructure[OrderManagement.Infrastructure]
        Infrastructure --> Application
        Application --> Domain[OrderManagement.Domain]
    end
    Infrastructure -->|EF Core / Npgsql| Postgres[(PostgreSQL)]
    Infrastructure -->|IDistributedCache| Redis[(Redis)]
```

Dependencies point inwards only. Domain and Application reference no EF Core, Npgsql, Redis or ASP.NET Core packages.

| Project | Responsibility |
| --- | --- |
| `OrderManagement.Domain` | Entities (`Product`, `Order` aggregate, `OrderItem`), invariants, `Result`/`Error` types, domain errors. No dependencies. |
| `OrderManagement.Application` | Use cases as commands/queries with handlers, FluentValidation validators, DTOs and manual mapping, ports (`IProductRepository`, `IOrderRepository`, `IUnitOfWork`, `ICacheService`, `IClock`), versioned product-list cache. |
| `OrderManagement.Infrastructure` | `OrderManagementDbContext`, one `IEntityTypeConfiguration` per entity, migrations, repositories, unit of work, Redis cache service, startup migration/seeding, DI registration. |
| `OrderManagement.Api` | Thin versioned controllers, ProblemDetails error handling, Serilog, Swagger, health checks, composition root (`Program.cs`). |

### Key design decisions

- **No MediatR or AutoMapper.** Handlers implement `ICommandHandler<TCommand, TResult>`, `ICommandHandler<TCommand>` or
  `IQueryHandler<TQuery, TResult>`. They are discovered by reflection and registered behind a **validation decorator**,
  so FluentValidation always runs before a handler. Mapping is written by hand (`ToResponse()` extension methods).
- **Result pattern.** Business failures return `Result`/`Result<T>` with a typed `Error` (code, message, type) instead of
  throwing. Controllers translate error types: Validation → 400, NotFound → 404, Conflict → 409.
- **Optimistic concurrency.** `Product` and `Order` use PostgreSQL's `xmin` system column as a row version. Two requests
  reserving the same stock can't both commit: the loser gets `409` with code `Concurrency.Conflict` and can retry.
- **One transaction per use case.** Handlers change tracked entities and call `IUnitOfWork.SaveChangesAsync` once. EF Core
  commits that in a single database transaction (for example, stock deduction and order creation).
- **Product list cache.** `GET /products` pages are cached in Redis (default 60 s). Every product change and every order
  create/cancel (both change stock) rotates a version stored in Redis that is part of every list key, so all cached pages
  go stale at once without key scans. The cache fails open: if Redis is down, requests go to the database.

## Endpoints

All business endpoints are under `/api/v1`. Swagger UI is at `/swagger`.

| Method | Route | Description | Success | Errors |
| --- | --- | --- | --- | --- |
| GET | `/products?page=1&pageSize=20&search=` | Paged products ordered by name, optional name search (cached) | 200 | 400 |
| GET | `/products/{id}` | Product by id | 200 | 404 |
| POST | `/products` | Create product (SKU unique, case-insensitive) | 201 + `Location` | 400, 409 |
| PUT | `/products/{id}` | Replace name, SKU, price, stock | 200 | 400, 404, 409 |
| DELETE | `/products/{id}` | Delete a product that no order references | 204 | 404, 409 |
| POST | `/orders` | Create order: checks products and stock, deducts stock, snapshots unit prices | 201 + `Location` | 400, 404, 409 |
| GET | `/orders/{id}` | Order with items | 200 | 404 |
| GET | `/orders?page=1&pageSize=20&status=Pending` | Paged orders, newest first, optional status filter | 200 | 400 |
| POST | `/orders/{id}/cancel` | Cancel a pending order and restore stock | 200 | 404, 409 |
| GET | `/health/live` | Liveness: the process is up (no dependency checks) | 200 | |
| GET | `/health/ready` | Readiness: PostgreSQL and Redis reachable | 200 | 503 |

Example:

```http
POST /api/v1/orders
Content-Type: application/json

{ "customerName": "Alice", "items": [ { "productId": "3fa85f64-5717-4562-b3fc-2c963f66afa6", "quantity": 2 } ] }
```

### Error format

Every error is an RFC 7807 `application/problem+json` response with a stable `code` and a `traceId` that matches the
logs:

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.10",
  "title": "Conflict",
  "status": 409,
  "detail": "Product '…' has 1 item(s) in stock but 3 were requested.",
  "code": "Product.InsufficientStock",
  "traceId": "00-5c1f…-01"
}
```

Validation failures (`code: Validation.Failed`) also contain an `errors` object keyed by JSON path, for example
`items[0].quantity`. Unexpected exceptions are logged and returned as a generic 500 without exception details.

## Configuration

All settings come from `appsettings.json`, `appsettings.{Environment}.json` and environment variables.
For environment variables, `__` replaces `:` (`ConnectionStrings:Postgres` → `ConnectionStrings__Postgres`).
Options are validated at startup, so a missing connection string or an invalid value stops the app with a clear message.

| Key / environment variable | Default | Description |
| --- | --- | --- |
| `ConnectionStrings__Postgres` | *(required)* | Npgsql connection string, e.g. `Host=db;Port=5432;Database=ordersdb;Username=postgres;Password=…` |
| `ConnectionStrings__Redis` | *(required)* | StackExchange.Redis configuration, e.g. `redis:6379,abortConnect=false` |
| `Database__MigrateOnStartup` | `false` (`true` in Development) | Apply pending EF Core migrations at startup |
| `Database__MigrationMaxAttempts` | `10` | Startup migration attempts before giving up (the DB container may start later than the API) |
| `Database__MigrationRetryDelaySeconds` | `5` | Delay between migration attempts |
| `Database__SeedSampleData` | `false` (`true` in Development) | Seed sample products into an empty DB; only honoured in Development |
| `Cache__ProductListTtlSeconds` | `60` | Lifetime of cached product list pages |
| `Swagger__Enabled` | `false` | Serve Swagger outside Development |
| `Serilog__MinimumLevel__Default` | `Information` | Log level (Serilog configuration section) |
| `ASPNETCORE_HTTP_PORTS` | `8080` in .NET 8 container images | HTTP port; the `http` launch profile also uses 8080 |
| `ASPNETCORE_ENVIRONMENT` | `Production` | `Development` enables Swagger, local connection strings, migrations and seeding |

Logs are written to the console as compact JSON (Serilog `RenderedCompactJsonFormatter`) for container log collectors.

## Running locally

Prerequisites: a .NET SDK that can build `net8.0` (`global.json` requires 8.0.100 or later and rolls forward to newer
major versions), the .NET 8 runtime, and PostgreSQL and Redis on localhost.
`appsettings.Development.json` expects:

- PostgreSQL on `localhost:5432`, database `ordersdb`, user `postgres`, password `postgres`
- Redis on `localhost:6379`

If you don't have them installed, one way to start both is:

```bash
docker run -d --name orders-postgres -e POSTGRES_DB=ordersdb -e POSTGRES_USER=postgres -e POSTGRES_PASSWORD=postgres -p 5432:5432 postgres:16-alpine
docker run -d --name orders-redis -p 6379:6379 redis:7-alpine
```

Then:

```bash
dotnet run --project src/OrderManagement.Api --launch-profile http
```

The API listens on <http://localhost:8080>, applies migrations, seeds sample products and serves Swagger at
<http://localhost:8080/swagger>.

### Migrations

`dotnet-ef` is pinned as a local tool. The design-time factory needs no database connection:

```bash
dotnet tool restore
dotnet ef migrations add <Name> -p src/OrderManagement.Infrastructure -s src/OrderManagement.Infrastructure -o Persistence/Migrations
dotnet ef migrations script --idempotent -p src/OrderManagement.Infrastructure -s src/OrderManagement.Infrastructure
```

## Building and testing

```bash
dotnet build OrderManagement.sln                                   # warnings are errors
dotnet test OrderManagement.sln --filter "Category!=Integration"   # unit tests, no Docker needed
dotnet test OrderManagement.sln --filter "Category=Integration"    # integration tests, Docker required
```

| Project | Scope |
| --- | --- |
| `OrderManagement.Domain.UnitTests` | Entity invariants: stock never negative, cancel rules, total calculation, `Result` semantics |
| `OrderManagement.Application.UnitTests` | Handlers with NSubstitute (order creation, out of stock, missing product, cancel and stock restore, cache invalidation), validators, the DI validation pipeline |
| `OrderManagement.Api.IntegrationTests` | `WebApplicationFactory` with Testcontainers (PostgreSQL 16, Redis 7): full product → order → cancel flow, conflicts, validation, cache freshness, readiness |

Integration tests are tagged `[Trait("Category", "Integration")]` and start their own throw-away containers.

## Repository conventions

- Central package management (`Directory.Packages.props`), shared build settings (`Directory.Build.props`:
  nullable, implicit usings, latest C#, warnings as errors, code style enforced in build) and `.editorconfig`.
- FluentAssertions is pinned to 7.x, the last Apache-2.0 licensed version.
- Conventional Commits (`feat:`, `fix:`, `test:`, `chore:`, `refactor:`, `docs:`).
