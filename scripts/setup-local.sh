#!/bin/bash
set -e

echo "Setting up local development environment..."

# Check prerequisites
command -v docker >/dev/null 2>&1 || { echo "Docker is required. Install from https://docker.com"; exit 1; }
command -v dotnet >/dev/null 2>&1 || { echo ".NET SDK is required. Install from https://dot.net"; exit 1; }

# Copy .env if not exists
if [ ! -f .env ]; then
    cp .env.example .env
    echo "Created .env from .env.example - update with your settings"
fi

# Start database
echo "Starting PostgreSQL..."
docker compose -f docker/docker-compose.yml up -d postgres

# Wait for database
echo "Waiting for database..."
sleep 3

# Restore packages
echo "Restoring NuGet packages..."
dotnet restore src/Api/dotnet10-api.csproj

# Run the API
echo "Starting API..."
echo "API will be available at http://localhost:5000"
echo "Scalar docs at http://localhost:5000/scalar/v1"
dotnet run --project src/Api/dotnet10-api.csproj
