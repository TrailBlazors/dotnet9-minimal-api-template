# .NET 9 Minimal API + Scalar | Railway Template

[![Deploy on Railway](https://railway.app/button.svg)](https://railway.app/template/TEMPLATE_ID)

A **production-ready** .NET 9 Minimal API template with Scalar API documentation, PostgreSQL, JWT authentication, and everything you need to build modern APIs on Railway.

## Features

- ✨ **.NET 9** Minimal API with C# 13
- 📖 **Scalar** API documentation (beautiful, interactive - better than Swagger)
- 🗄️ **PostgreSQL** with Entity Framework Core (auto-migrations)
- 🔐 **JWT Authentication** (register, login, refresh tokens)
- ✅ **FluentValidation** for input validation
- 📝 **Serilog** structured logging (Railway-friendly)
- 💚 **Health Checks** (database, liveness, readiness)
- 🛡️ **Global Error Handling** middleware
- 🌐 **CORS** fully configured
- ⚡ **Rate Limiting** built-in
- 🐳 **Docker** multi-stage optimized build
- 🚂 **Railway** one-click deploy with auto database provisioning

## Quick Start

### Deploy to Railway (Recommended)

1. Click the **Deploy on Railway** button above
2. Railway will provision PostgreSQL automatically
3. Your API will be live in ~2 minutes
4. Visit `/scalar/v1` for interactive API docs

### Local Development

```bash
# Clone the repo
git clone https://github.com/yourusername/dotnet9-minimal-api-template.git
cd dotnet9-minimal-api-template

# Start with Docker Compose (API + PostgreSQL)
docker compose -f docker/docker-compose.yml up

# Or use the setup script
./scripts/setup-local.sh
```

**API:** http://localhost:5000
**Scalar Docs:** http://localhost:5000/scalar/v1

## API Endpoints

### Authentication
| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| POST | `/api/auth/register` | Register new user | No |
| POST | `/api/auth/login` | Login and get JWT | No |
| POST | `/api/auth/refresh` | Refresh access token | No |
| GET | `/api/auth/me` | Get current user | Yes |

### Todos (Full CRUD)
| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| GET | `/api/todos` | List todos (paginated) | Yes |
| GET | `/api/todos/{id}` | Get single todo | Yes |
| POST | `/api/todos` | Create todo | Yes |
| PUT | `/api/todos/{id}` | Update todo | Yes |
| DELETE | `/api/todos/{id}` | Delete todo | Yes |
| GET | `/api/todos/search?query=` | Search todos | Yes |

### Users
| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| GET | `/api/users/me` | Get profile | Yes |
| PUT | `/api/users/me` | Update profile | Yes |
| GET | `/api/users/me/stats` | Todo statistics | Yes |

### Health
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/health` | Full health check |
| GET | `/health/live` | Liveness probe |
| GET | `/health/ready` | Readiness probe |

## Demo Account

A demo account is seeded automatically:
- **Email:** `demo@example.com`
- **Password:** `Demo123!`

## Project Structure

```
├── src/Api/
│   ├── Program.cs              # Application entry point
│   ├── Endpoints/              # Minimal API endpoint definitions
│   ├── Models/                 # Entities, DTOs, Responses
│   ├── Data/                   # DbContext, migrations, seed data
│   ├── Services/               # Business logic (Todo, Auth, JWT)
│   ├── Validators/             # FluentValidation validators
│   ├── Middleware/              # Error handling, logging, rate limiting
│   └── Extensions/             # Service registration helpers
├── docker/
│   ├── Dockerfile              # Production multi-stage build
│   ├── Dockerfile.dev          # Development with hot reload
│   └── docker-compose.yml      # Local dev (API + PostgreSQL)
├── railway/
│   ├── railway.toml            # Railway deployment config
│   └── railway-template.json   # Template metadata
├── scripts/                    # Setup and migration scripts
└── .github/workflows/          # CI/CD pipelines
```

## Environment Variables

| Variable | Description | Default |
|----------|-------------|---------|
| `DATABASE_URL` | PostgreSQL connection (Railway auto-sets) | - |
| `JWT__SECRET` | JWT signing key (min 32 chars) | dev key |
| `JWT__ISSUER` | JWT issuer | DotNet9API |
| `JWT__AUDIENCE` | JWT audience | DotNet9API |
| `JWT__EXPIRATIONMINUTES` | Token expiry in minutes | 60 |
| `ASPNETCORE_ENVIRONMENT` | Runtime environment | Production |
| `RATELIMIT__MAXREQUESTS` | Max requests per window | 100 |
| `RATELIMIT__TIMEWINDOWMINUTES` | Rate limit window | 1 |

## Extending the Template

### Add a New Entity

1. Create the model in `Models/Entities/`
2. Add a `DbSet<T>` to `AppDbContext`
3. Create DTOs in `Models/DTOs/`
4. Create a service in `Services/`
5. Create endpoints in `Endpoints/`
6. Add validators in `Validators/`
7. Run migrations: `./scripts/migrate.sh add NewEntity`

### Example: Adding a new endpoint

```csharp
// Endpoints/ProductEndpoints.cs
public static class ProductEndpoints
{
    public static void MapProductEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/products")
            .WithTags("Products")
            .RequireAuthorization();

        group.MapGet("/", async (IProductService service) =>
        {
            var products = await service.GetAllAsync();
            return Results.Ok(ApiResponse.Ok(products));
        })
        .WithName("GetProducts")
        .WithSummary("Get all products");
    }
}
```

## Tech Stack

- .NET 9 + ASP.NET Core Minimal API
- Scalar (API Documentation)
- PostgreSQL 17 + Entity Framework Core
- JWT Bearer Authentication + BCrypt
- FluentValidation
- Serilog (Structured Logging)
- Docker (Multi-stage Build)

## Learn More

- [ASP.NET Core Minimal APIs](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis)
- [Scalar API Documentation](https://scalar.com)
- [Railway Deployment](https://docs.railway.app)
- [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/)

## License

[MIT](LICENSE)
