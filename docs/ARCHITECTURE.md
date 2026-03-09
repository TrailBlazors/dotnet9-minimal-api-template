# Architecture Overview

## Design Principles

- **Minimal API** - Lightweight, fast, no controllers needed
- **Clean separation** - Endpoints, Services, Data, Models
- **Production-ready** - Logging, health checks, error handling, security
- **Railway-optimized** - Auto-migrations, DATABASE_URL parsing, health check integration

## Request Flow

```
Client Request
    │
    ▼
ExceptionHandlerMiddleware  →  Catches unhandled errors
    │
    ▼
RequestLoggingMiddleware    →  Logs request/response timing
    │
    ▼
RateLimitMiddleware         →  Enforces rate limits
    │
    ▼
CORS Middleware             →  Handles cross-origin requests
    │
    ▼
Authentication Middleware   →  Validates JWT tokens
    │
    ▼
Authorization Middleware    →  Checks access permissions
    │
    ▼
Endpoint Handler            →  Processes the request
    │
    ├── Validation (FluentValidation)
    ├── Service Layer (Business Logic)
    └── Data Layer (EF Core → PostgreSQL)
    │
    ▼
API Response (JSON)
```

## Layer Responsibilities

### Endpoints
Define HTTP routes and handle request/response mapping. Minimal API style with route groups and OpenAPI metadata.

### Services
Contain business logic. Each service has an interface for testability and DI.

### Data
Entity Framework Core DbContext with automatic timestamp management (CreatedAt/UpdatedAt).

### Models
- **Entities** - Database models with BaseEntity for common fields
- **DTOs** - Data transfer objects for API input
- **Responses** - Standardized API response wrappers

### Middleware
Cross-cutting concerns: error handling, logging, rate limiting.

### Extensions
Service registration helpers to keep Program.cs clean and organized.

## Database

PostgreSQL with EF Core. Migrations run automatically on startup.

The `DATABASE_URL` environment variable (provided by Railway) is parsed from `postgres://user:pass@host:port/db` format into a standard Npgsql connection string.

## Authentication

JWT Bearer token authentication:
1. User registers/logs in via `/api/auth/register` or `/api/auth/login`
2. Server returns an access token + refresh token
3. Client includes `Authorization: Bearer <token>` in subsequent requests
4. Middleware validates the token and extracts user claims
5. Endpoints access user ID via `ClaimsPrincipal`

Passwords are hashed with BCrypt. Tokens are signed with HMAC-SHA256.
