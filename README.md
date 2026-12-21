# Product Catalog Minimal API

A .NET 11 Minimal API sample for managing products with ASP.NET Core, EF Core, and SQLite. This project accompanies the [Building Production-Ready .NET 11 Minimal APIs](https://overtimetechie.com/posts/dotnet-11-minimal-apis/) article. The article is also available in this workspace at [dotnet-11-minimal-apis.md](../../overtimetechie/src/content/posts/dotnet-11-minimal-apis.md).

> This is a learning sample, not a production-secured service. The API registers authentication and authorization middleware but does not configure an authentication scheme or require authorization on its routes.

## Requirements

- .NET 11 SDK
- `dotnet-ef` 11.0.1 (for applying or creating EF Core migrations)

The project targets `net11.0` and uses ASP.NET Core OpenAPI, EF Core SQLite, and Swashbuckle packages at version 11.0.1.

## Run locally

From this directory, restore dependencies, apply the included database migration, and start the API:

```bash
dotnet restore ProductCatalog.slnx
dotnet tool install --global dotnet-ef --version 11.0.1
dotnet ef database update --project ProductCatalog
dotnet run --project ProductCatalog
```

If `dotnet-ef` is already installed, update it instead:

```bash
dotnet tool update --global dotnet-ef --version 11.0.1
```

The SQLite connection string is in `ProductCatalog/appsettings.Development.json`; EF Core creates `products.db` when the migration is applied.

When the app is running, use the URLs printed by `dotnet run`:

- Swagger UI: `/swagger`
- OpenAPI JSON: `/openapi/v1.json`
- Health check: `/health`

## Endpoints

All product routes use the `/api/products` prefix.

| Method | Route | Behavior |
| --- | --- | --- |
| `GET` | `/api/products` | List products, ordered by name |
| `GET` | `/api/products/{id}` | Get one product; returns 404 if missing |
| `POST` | `/api/products` | Create a product; returns 201 or 400 |
| `PUT` | `/api/products/{id}` | Replace a product's name and price; returns 204, 400, or 404 |
| `DELETE` | `/api/products/{id}` | Delete a product; returns 204 or 404 |

Create a product with:

```bash
curl -X POST http://localhost:5000/api/products \
  -H "Content-Type: application/json" \
  -d "{\"name\":\"Keyboard\",\"price\":89.99}"
```

Replace `http://localhost:5000` with the HTTP or HTTPS address reported by the running app.

Product names must contain non-whitespace text and be at most 200 characters. Prices must be greater than zero. Create and update requests trim surrounding whitespace from names.

## Database migrations

The repository includes an `InitialCreate` migration. Apply it locally with:

```bash
dotnet ef database update --project ProductCatalog
```

To add a migration after changing the EF Core model:

```bash
dotnet ef migrations add DescriptiveMigrationName --project ProductCatalog
dotnet ef database update --project ProductCatalog
```

Commit migrations with the code that changes the model. For deployed environments, apply migrations in a controlled release step and back up production data; do not rely on a developer's local SQLite database.

## Important limitations

- **Authentication is not configured:** `AddAuthentication()` has no scheme, and product routes do not call `RequireAuthorization()`. Configure a real scheme and explicitly protect routes before exposing non-public data.
- **Validation metadata needs alignment:** the POST endpoint advertises a validation-problem response in OpenAPI, but currently returns `BadRequest<string>`. Document the 400 string response or change the handler and metadata together.
- **No automated test project is included:** add integration tests with an isolated database before relying on this sample for production behavior.
- Configure production connection strings and secrets outside source control. Add deployment-specific logging, health checks, HTTPS, CORS, and rate limiting as required by the service.
