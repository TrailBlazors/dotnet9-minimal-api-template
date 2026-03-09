#!/bin/bash
set -e

# Run EF Core migrations
# Usage: ./scripts/migrate.sh [add|update|remove] [migration-name]

ACTION=${1:-update}
MIGRATION_NAME=${2:-$(date +%Y%m%d%H%M%S)}
PROJECT="src/Api/dotnet10-api.csproj"

case $ACTION in
    add)
        echo "Adding migration: $MIGRATION_NAME"
        dotnet ef migrations add "$MIGRATION_NAME" --project "$PROJECT" --output-dir Data/Migrations
        ;;
    update)
        echo "Applying migrations..."
        dotnet ef database update --project "$PROJECT"
        ;;
    remove)
        echo "Removing last migration..."
        dotnet ef migrations remove --project "$PROJECT"
        ;;
    *)
        echo "Usage: $0 [add|update|remove] [migration-name]"
        exit 1
        ;;
esac

echo "Done!"
