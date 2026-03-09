# API Examples

## Authentication

### Register a New User

```bash
curl -X POST https://your-api.railway.app/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "user@example.com",
    "password": "SecurePass123!",
    "firstName": "John",
    "lastName": "Doe"
  }'
```

**Response (200):**
```json
{
  "success": true,
  "data": {
    "accessToken": "eyJhbGciOiJIUzI1NiIs...",
    "refreshToken": "dGhpc2lzYXJlZnJlc2h0b2tlbg==",
    "expiresIn": 3600,
    "tokenType": "Bearer"
  },
  "message": "Registration successful"
}
```

### Login

```bash
curl -X POST https://your-api.railway.app/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "demo@example.com",
    "password": "Demo123!"
  }'
```

### Get Current User (Protected)

```bash
curl https://your-api.railway.app/api/auth/me \
  -H "Authorization: Bearer YOUR_ACCESS_TOKEN"
```

## Todos

### Create a Todo

```bash
curl -X POST https://your-api.railway.app/api/todos \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_ACCESS_TOKEN" \
  -d '{
    "title": "Learn .NET 9",
    "description": "Build a minimal API with Scalar docs",
    "dueDate": "2025-12-31T00:00:00Z"
  }'
```

**Response (201):**
```json
{
  "success": true,
  "data": {
    "id": "550e8400-e29b-41d4-a716-446655440000",
    "title": "Learn .NET 9",
    "description": "Build a minimal API with Scalar docs",
    "isCompleted": false,
    "dueDate": "2025-12-31T00:00:00Z",
    "createdAt": "2025-03-08T12:00:00Z",
    "updatedAt": "2025-03-08T12:00:00Z"
  },
  "message": "Todo created successfully"
}
```

### List Todos (Paginated)

```bash
curl "https://your-api.railway.app/api/todos?page=1&pageSize=10" \
  -H "Authorization: Bearer YOUR_ACCESS_TOKEN"
```

**Response (200):**
```json
{
  "success": true,
  "data": [...],
  "page": 1,
  "pageSize": 10,
  "totalCount": 25,
  "totalPages": 3,
  "hasNextPage": true,
  "hasPreviousPage": false
}
```

### Update a Todo

```bash
curl -X PUT https://your-api.railway.app/api/todos/YOUR_TODO_ID \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_ACCESS_TOKEN" \
  -d '{
    "isCompleted": true
  }'
```

### Delete a Todo

```bash
curl -X DELETE https://your-api.railway.app/api/todos/YOUR_TODO_ID \
  -H "Authorization: Bearer YOUR_ACCESS_TOKEN"
```

### Search Todos

```bash
curl "https://your-api.railway.app/api/todos/search?query=learn&page=1&pageSize=10" \
  -H "Authorization: Bearer YOUR_ACCESS_TOKEN"
```

## Health Checks

```bash
# Full health check
curl https://your-api.railway.app/health

# Liveness probe
curl https://your-api.railway.app/health/live

# Readiness probe
curl https://your-api.railway.app/health/ready
```

## Validation Errors

When validation fails, you get a standard problem details response:

```bash
curl -X POST https://your-api.railway.app/api/todos \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_ACCESS_TOKEN" \
  -d '{"title": ""}'
```

**Response (400):**
```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Title": ["Title is required"]
  }
}
```
