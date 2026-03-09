# Deployment Guide

## Railway (Recommended)

### One-Click Deploy

1. Click the **Deploy on Railway** button in the README
2. Railway automatically:
   - Provisions a PostgreSQL database
   - Sets `DATABASE_URL` environment variable
   - Generates a `JWT__SECRET`
   - Builds and deploys the Docker image
3. Your API is live in ~2 minutes

### Manual Deploy

1. Install Railway CLI: `npm i -g @railway/cli`
2. Login: `railway login`
3. Initialize: `railway init`
4. Add PostgreSQL: `railway add --plugin postgresql`
5. Set environment variables:
   ```bash
   railway variables set JWT__SECRET=$(openssl rand -base64 48)
   railway variables set JWT__ISSUER=DotNet10API
   railway variables set JWT__AUDIENCE=DotNet10API
   ```
6. Deploy: `railway up`

### GitHub Integration

1. Push your repo to GitHub
2. Connect to Railway via the dashboard
3. Railway auto-deploys on every push to `main`

### CI/CD with GitHub Actions

Set the `RAILWAY_TOKEN` secret in your GitHub repo:

1. Go to Railway dashboard > Account > Tokens
2. Create a new token
3. Add it as `RAILWAY_TOKEN` in GitHub repo Settings > Secrets

## Docker

### Build and Run

```bash
docker build -f docker/Dockerfile -t dotnet10-api .
docker run -p 8080:8080 \
  -e DATABASE_URL=postgres://user:pass@host:5432/db \
  -e JWT__SECRET=your-secret-key-min-32-chars \
  dotnet10-api
```

### Docker Compose (Production-like)

```bash
docker compose -f docker/docker-compose.yml up -d
```

## Health Checks

Once deployed, verify:

- `GET /health` - Full health check with database status
- `GET /health/live` - Liveness probe (is the process running?)
- `GET /health/ready` - Readiness probe (are dependencies ready?)

Railway uses `/health` for automatic health monitoring.
