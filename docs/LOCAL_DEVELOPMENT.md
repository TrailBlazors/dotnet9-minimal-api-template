# Local Development Guide

## Prerequisites

- [.NET 9 SDK](https://dot.net/download) (or .NET 9)
- [Docker](https://docker.com) (for PostgreSQL)
- A code editor (VS Code, Rider, Visual Studio)

## Quick Start

### Option 1: Docker Compose (Easiest)

```bash
docker compose -f docker/docker-compose.yml up
```

This starts both the API and PostgreSQL. The API runs at http://localhost:5000.

### Option 2: Manual Setup

1. Start PostgreSQL:
   ```bash
   docker run -d --name dotnet10-postgres \
     -e POSTGRES_USER=postgres \
     -e POSTGRES_PASSWORD=postgres \
     -e POSTGRES_DB=dotnet10api \
     -p 5432:5432 \
     postgres:17-alpine
   ```

2. Copy environment file:
   ```bash
   cp .env.example .env
   ```

3. Run the API:
   ```bash
   dotnet run --project src/Api/dotnet10-api.csproj
   ```

## Database Migrations

### Add a new migration
```bash
./scripts/migrate.sh add YourMigrationName
```

### Apply migrations
```bash
./scripts/migrate.sh update
```

### Remove last migration
```bash
./scripts/migrate.sh remove
```

Migrations are applied automatically on startup in all environments.

## Testing the API

### Using Scalar (Recommended)

Open http://localhost:5000/scalar/v1 for interactive API documentation where you can test all endpoints directly in the browser.

### Using curl

```bash
# Register
curl -X POST http://localhost:5000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"email":"test@example.com","password":"Test123!@","firstName":"Test","lastName":"User"}'

# Login
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"demo@example.com","password":"Demo123!"}'

# Use the token from login response
TOKEN="your-jwt-token-here"

# Create a todo
curl -X POST http://localhost:5000/api/todos \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer $TOKEN" \
  -d '{"title":"My first todo","description":"Testing the API"}'

# List todos
curl http://localhost:5000/api/todos \
  -H "Authorization: Bearer $TOKEN"
```

## Hot Reload

When using `dotnet watch`, changes to C# files are applied automatically:

```bash
dotnet watch run --project src/Api/dotnet10-api.csproj
```
