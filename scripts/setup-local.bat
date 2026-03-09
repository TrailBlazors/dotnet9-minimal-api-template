@echo off
echo Setting up local development environment...

:: Check prerequisites
where docker >nul 2>&1 || (echo Docker is required. Install from https://docker.com && exit /b 1)
where dotnet >nul 2>&1 || (echo .NET SDK is required. Install from https://dot.net && exit /b 1)

:: Copy .env if not exists
if not exist .env (
    copy .env.example .env
    echo Created .env from .env.example - update with your settings
)

:: Start database
echo Starting PostgreSQL...
docker compose -f docker/docker-compose.yml up -d postgres

:: Wait for database
echo Waiting for database...
timeout /t 3 /nobreak >nul

:: Restore packages
echo Restoring NuGet packages...
dotnet restore src\Api\dotnet10-api.csproj

:: Run the API
echo Starting API...
echo API will be available at http://localhost:5000
echo Scalar docs at http://localhost:5000/scalar/v1
dotnet run --project src\Api\dotnet10-api.csproj
