#!/bin/bash
set -e

echo "================================================"
echo "Transaction Aggregation Platform Deployment"
echo "Financial Production Stack"
echo "Author: DarrenNaidoo_capitec"
echo "================================================"
echo ""

# Check prerequisites
if ! command -v docker &> /dev/null; then
    echo "❌ Docker not installed"
    exit 1
fi

if ! command -v dotnet &> /dev/null; then
    echo "❌ .NET SDK not installed"
    exit 1
fi

if ! docker info > /dev/null 2>&1; then
    echo "❌ Docker not running"
    exit 1
fi

echo "✅ Prerequisites OK"
echo ""

# Stop existing containers
echo "🛑 Stopping existing containers..."
docker-compose down 2>/dev/null || true
echo ""

# Build application locally
echo "🔨 Building application..."
rm -rf ./publish

dotnet publish src/TransactionAggregation.API/TransactionAggregation.API.csproj \
    -c Release \
    -o ./publish \
    --nologo \
    /p:UseAppHost=false

if [ ! -f "./publish/TransactionAggregation.API.dll" ]; then
    echo "❌ Build failed"
    exit 1
fi

echo "✅ Build complete"
echo ""

# Build Docker image
echo "🐳 Building Docker image..."
docker build -t transaction-api:latest -f Dockerfile . --quiet

echo "✅ Docker image built"
echo ""

# Start services
echo "🚀 Starting services..."
docker-compose up -d

echo ""
echo "⏳ Waiting for PostgreSQL..."
for i in {1..30}; do
    if docker exec transaction-postgres pg_isready -U postgres > /dev/null 2>&1; then
        echo "✅ PostgreSQL ready"
        break
    fi
    
    if [ $i -eq 30 ]; then
        echo "❌ PostgreSQL timeout"
        exit 1
    fi
    
    sleep 1
done

echo ""

# Run database migrations
echo "🗄️  Running database migrations..."

dotnet ef database update \
    --project src/TransactionAggregation.Infrastructure \
    --startup-project src/TransactionAggregation.API \
    --connection "Host=localhost;Port=5432;Database=transaction_aggregation_db;Username=postgres;Password=postgres" \
    --no-build \
    2>&1 | grep -E "Build|Applying|Done|succeeded" || true

if [ ${PIPESTATUS[0]} -eq 0 ]; then
    echo "✅ Database migrations applied"
else
    echo "⚠️  Migration check (may already be up to date)"
fi

echo ""

# Wait for API health
echo "⏳ Waiting for API..."
for i in {1..30}; do
    HEALTH=$(curl -s http://localhost:5175/health 2>/dev/null || echo "not ready")
    
    if [[ "$HEALTH" == *"Healthy"* ]]; then
        echo "✅ API is healthy"
        break
    fi
    
    if [ $i -eq 30 ]; then
        echo "⚠️  API still starting (check logs: docker-compose logs api)"
    fi
    
    sleep 2
done

echo ""
echo "================================================"
echo "✅ Deployment Complete"
echo "================================================"
echo ""
echo "🌐 Access Points:"
echo "  API:          http://localhost:5175"
echo "  Swagger:      http://localhost:5175/swagger"
echo "  Health:       http://localhost:5175/health"
echo "  PostgreSQL:   localhost:5432 (psql -h localhost -U postgres -d transaction_aggregation_db)"
echo ""
echo "🔐 Demo Credentials:"
echo "  Username: john.developer"
echo "  Password: Demo@2025"
echo ""
echo "📊 Quick Test:"
echo '  curl -X POST "http://localhost:5175/api/v1/auth/login" \'
echo '    -H "Content-Type: application/json" \'
echo '    -d '"'"'{"username":"john.developer","password":"Demo@2025"}'"'"
echo ""
echo "📝 Commands:"
echo "  View logs:       docker-compose logs -f api"
echo "  Stop platform:   docker-compose down"
echo "  Database access: docker exec -it transaction-postgres psql -U postgres -d transaction_aggregation_db"
echo "  Run tests:       ./test-platform.sh"
echo ""