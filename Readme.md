# Transaction Aggregation API

> **A financial transaction management system built with Clean Architecture, CQRS, and JWT authentication**

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![Clean Architecture](https://img.shields.io/badge/Architecture-Clean-green)](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
[![CQRS](https://img.shields.io/badge/Pattern-CQRS-blue)](https://martinfowler.com/bliki/CQRS.html)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-336791?logo=postgresql)](https://www.postgresql.org/)
[![Docker](https://img.shields.io/badge/Docker-Production%20Ready-2496ED?logo=docker)](https://www.docker.com/)
[![JWT](https://img.shields.io/badge/Security-JWT-orange)](https://jwt.io/)

**Built by:** Darren Naidoo  
**Technology Focus:** Backend Software Engineering  
**Architecture:** Clean Architecture + Domain-Driven Design  
**Status:** Production-Ready Demo Platform

---

## 📋 Table of Contents

- [🎯 Overview](#-overview)
- [🏗️ Enterprise Architecture & Design Patterns](#%EF%B8%8F-enterprise-architecture--design-patterns)  
- [🛠️ Advanced Technology Stack](#%EF%B8%8F-advanced-technology-stack)
- [🚀 Quick Evaluation Setup](#-quick-evaluation-setup)
- [🔨 Building and Running](#-building-and-running)
- [🧪 Testing](#-testing)
- [📚 API Documentation](#-api-documentation)
- [💻 Development](#-development)
- [🐳 Docker Deployment](#-docker-deployment)
- [📄 License](#-license)

---

## 🎯 Overview

The **Transaction Aggregation Platform** is a production-ready financial system built to showcase advanced backend engineering skills. This platform demonstrates expertise in enterprise software architecture, security patterns, and modern development practices expected in senior backend engineering roles.

### 🚀 **One-Command Setup**

Get the complete platform running instantly:

```bash
./deploy.sh    # Complete deployment (API + Database + Tests)
./test-platform.sh    # Full system validation suite
```

### 💡 **Key Features & Implementation**

**Architecture & Design:**
- ✅ **Clean Architecture** - Proper separation of concerns across domain boundaries
- ✅ **CQRS + MediatR** - Command/Query segregation for scalable operations  
- ✅ **Domain-Driven Design** - Rich domain models with business logic encapsulation
- ✅ **Dependency Injection** - Loose coupling and testable architecture
- ✅ **Repository Pattern** - Data access abstraction and unit of work

**Security & Performance:**
- ✅ **JWT Security** - Role-based authentication with proper claims management
- ✅ **Multi-Source Data Aggregation** - CoreBanking, Mobile, ATM integration simulation
- ✅ **Database Transactions** - ACID compliance with EF Core and PostgreSQL
- ✅ **Error Handling** - Global exception handling with structured logging
- ✅ **Rate Limiting** - DDoS protection and API throttling
- ✅ **Health Checks** - Kubernetes-ready health endpoints
- ✅ **Docker Production** - Multi-stage builds with optimized images

**Testing & Documentation:**
- ✅ **Comprehensive Testing** - Unit, integration, and end-to-end test coverage
- ✅ **Validation Pipeline** - FluentValidation with custom business rules  
- ✅ **Structured Logging** - Serilog with correlation tracking
- ✅ **API Documentation** - OpenAPI/Swagger with complete endpoint documentation

**Configuration & Deployment:**
- ✅ **Environment-Based Config** - Separate settings for dev/staging/production
- ✅ **Strongly-Typed Settings** - IOptions pattern with validation
- ✅ **Flexible Demo Users** - Configurable test accounts (disabled in production)
- ✅ **External Data Files** - Merchant data in separate JSON for easy maintenance
- ✅ **Hot Reload** - Configuration changes without restart

### 🎯 **Technical Complexity Highlights**

- **Multi-layered Security**: JWT with custom claims, CORS, rate limiting
- **Transaction Deduplication**: Advanced algorithms for financial data integrity
- **Pagination & Filtering**: High-performance query optimization
- **Async/Await Patterns**: Non-blocking I/O throughout the application
- **Middleware Pipeline**: Custom middleware for logging, auth, and error handling

---

## 🏗️ **Enterprise Architecture & Design Patterns**

### **Technical Implementation Highlights**

This platform demonstrates advanced backend development capabilities through:

#### **🎯 Architecture Patterns**
- **Clean Architecture**: Proper dependency inversion across all layers
- **Domain-Driven Design**: Rich domain models with encapsulated business logic  
- **CQRS**: Command/Query separation for optimal read/write performance
- **Repository Pattern**: Data access abstraction with unit of work
- **Mediator Pattern**: Decoupled request/response handling

#### **🔐 Security Implementation**
- **JWT with Custom Claims**: Role-based authorization with granular permissions
- **Middleware Pipeline**: Custom security, logging, and error handling
- **Rate Limiting**: Per-endpoint DDoS protection with configurable thresholds
- **CORS Policy**: Secure cross-origin resource sharing configuration

#### **⚡ Performance & Scalability**
- **Async/Await Throughout**: Non-blocking I/O for high concurrency
- **EF Core Optimizations**: Query optimization, change tracking, connection pooling  
- **Pagination Strategy**: Efficient large dataset handling with cursor-based pagination
- **Memory Management**: Proper disposal patterns, using statements, IAsyncDisposable

#### **🛠️ Production Features**
- **Multi-Stage Docker Builds**: Optimized container images for production
- **Health Check Implementation**: Deep database connectivity validation
- **Structured Logging**: Correlation IDs, performance metrics, error tracking
- **Database Migrations**: Code-first schema management with rollback support

## Architecture

This project implements **Clean Architecture** principles with clear separation of concerns:

```
┌─────────────────────────────────────────────────────────┐
│              API Layer (Presentation)                   │
│  Controllers, Middleware, JWT Auth, Swagger            │
└────────────────────────┬────────────────────────────────┘
                         │
┌────────────────────────▼────────────────────────────────┐
│           Application Layer (Use Cases)                 │
│  CQRS Commands/Queries, Handlers, Validators           │
└────────────────────────┬────────────────────────────────┘
                         │
┌────────────────────────▼────────────────────────────────┐
│        Infrastructure Layer (Data Access)               │
│  Entity Framework, Repositories, Database Context      │
└────────────────────────┬────────────────────────────────┘
                         │
┌────────────────────────▼────────────────────────────────┐
│            Domain Layer (Business Logic)                │
│  Entities, Enums, Domain Services                      │
└─────────────────────────────────────────────────────────┘
```

### Key Design Patterns

- **CQRS**: Commands and Queries separated using MediatR
- **Repository Pattern**: Data access abstraction
- **Dependency Injection**: Loose coupling between layers  
- **Middleware Pipeline**: Cross-cutting concerns (logging, auth, etc.)
- **Domain-Driven Design**: Rich domain entities with encapsulation

---

## 🛠️ **Advanced Technology Stack**

### **Core Backend Technologies**

| Technology | Version | Implementation Focus |
|------------|---------|---------------------|
| **.NET** | 8.0 | Latest LTS with performance optimizations |
| **ASP.NET Core** | 8.0 | Minimal APIs, middleware pipeline, DI container |
| **Entity Framework Core** | 8.0 | Code-first, migrations, query optimization |
| **MediatR** | 12.2.0 | CQRS pattern, pipeline behaviors, notifications |
| **FluentValidation** | 11.9.0 | Complex business rule validation |
| **Serilog** | 8.0.0 | Structured logging with correlation IDs |

### **Enterprise Security & Middleware**

| Component | Purpose | Implementation |
|-----------|---------|----------------|
| **JWT Authentication** | Stateless security | Custom claims, role-based auth |
| **Rate Limiting** | DDoS protection | Per-IP throttling with memory cache |
| **CORS Policy** | Cross-origin security | Configurable origins, headers, methods |
| **Exception Handling** | Global error management | Custom middleware with structured responses |
| **Request/Response Logging** | Observability | Performance metrics, correlation tracking |

### **Data & Infrastructure**

| Technology | Configuration | Advanced Features |
|------------|---------------|-------------------|
| **PostgreSQL 16** | Alpine container | Connection pooling, health checks |
| **Docker Multi-Stage** | Optimized images | Build cache, security scanning |
| **Health Checks** | Kubernetes-ready | Deep database connectivity validation |

### **Testing & Quality**

- **xUnit** - Unit testing framework with custom fixtures
- **Moq** - Mocking framework for dependency isolation  
- **FluentAssertions** - Expressive test assertions
- **Microsoft.AspNetCore.Mvc.Testing** - Integration test server
- **InMemory Database** - Fast test execution

---

## 🚀 **Quick Evaluation Setup**

### Prerequisites

Ensure you have Docker Desktop running - that's it! The scripts handle everything else.

### **⚡ Instant Deployment**

The platform includes production-ready automation scripts for immediate evaluation:

#### **1️⃣ Complete Platform Deployment**
```bash
git clone [repository-url]
cd TransactionAggregationAPI
./deploy.sh
```

**What `deploy.sh` does:**
- ✅ Validates system prerequisites (Docker, .NET)
- ✅ Builds optimized Release binaries
- ✅ Creates production Docker images
- ✅ Starts multi-container PostgreSQL + API stack
- ✅ Runs database migrations automatically  
- ✅ Performs health checks and readiness validation
- ✅ Provides access endpoints and demo credentials

#### **2️⃣ Demo Data Population**
```bash
./demo-data.sh
```

**What `demo-data.sh` provides:**
- ✅ **8 Customer Profiles** - Varied transaction patterns (Premium, Student, Corporate, etc.)
- ✅ **Multi-Source Data** - Realistic transactions from CoreBanking, Mobile, ATM systems
- ✅ **Smart Categorization** - Auto-categorized transactions using 150+ merchant codes
- ✅ **Performance Metrics** - Real-time aggregation and deduplication statistics
- ✅ **Demo-Ready Dataset** - Perfect for presentations and API demonstrations

#### **3️⃣ Comprehensive System Testing**
```bash
./test-platform.sh
```

**What `test-platform.sh` validates:**
- ✅ **Health Checks** - API and Database connectivity
- ✅ **JWT Authentication** - Token generation and validation
- ✅ **Authorization** - Role-based access control  
- ✅ **Multi-Source Aggregation** - Data source simulation
- ✅ **CQRS Operations** - Command/Query pattern validation
- ✅ **Database Integration** - Transaction persistence
- ✅ **API Endpoints** - All controller methods

### **🎯 Evaluation Ready**

After running both scripts, you'll have:
- **Live API** at `http://localhost:5175`
- **Interactive Swagger** at `http://localhost:5175/swagger`  
- **Test Results** showing all system capabilities
- **Demo Credentials** for immediate API testing

---

## 🔨 Building and Running

### Option 1: Docker (Recommended)

The easiest way to run the complete application:

```bash
# Start all services (API + PostgreSQL)
docker-compose up -d

# View logs
docker-compose logs -f

# Stop services
docker-compose down

# Stop and remove data
docker-compose down -v
```

### Option 2: Local Development

For development with hot reload:

1. **Start PostgreSQL only**
   ```bash
   docker-compose -f docker-compose.dev.yml up -d
   ```

2. **Run the API locally**
   ```bash
   cd src/TransactionAggregation.API
   dotnet restore
   dotnet run
   ```

3. **Access the API**
   - API: http://localhost:5175
   - Swagger: http://localhost:5175/swagger

### Option 3: Manual Build

```bash
# Restore dependencies
dotnet restore

# Build the solution
dotnet build

# Run tests
dotnet test

# Run the API
cd src/TransactionAggregation.API
dotnet run
```

### Environment Configuration

The application uses these environment variables:

```bash
# Database
POSTGRES_PASSWORD=postgres
CONNECTION_STRING=Host=localhost;Port=5432;Database=transaction_aggregation_db;Username=postgres;Password=postgres

# JWT Authentication
JWT_SECRET_KEY=your-secret-key-here
JWT_ISSUER=https://api.transaction.local
JWT_AUDIENCE=https://api.transaction.local

# Logging
LOG_LEVEL=Information
```

---

## 🧪 Testing

### Running Tests

```bash
# Run all tests
dotnet test

# Run with coverage
dotnet test --collect:"XPlat Code Coverage"

# Run specific test project
dotnet test src/TransactionAggregation.Tests
```

### Test Structure

The project includes:

- **Unit Tests**: Testing individual components in isolation
- **Integration Tests**: Testing API endpoints with test database
- **Test Fixtures**: Shared test data and setup

### Test Categories

```bash
# Unit tests for domain entities
src/TransactionAggregation.Tests/Unit/Domain/

# Unit tests for application logic
src/TransactionAggregation.Tests/Unit/Application/

# Integration tests for API endpoints  
src/TransactionAggregation.Tests/Integration/
```

### Manual API Testing

1. **Get Authentication Token**
   ```bash
   curl -X POST "http://localhost:5175/api/v1/auth/login" \
     -H "Content-Type: application/json" \
     -d '{"username":"john.developer","password":"Demo@2025"}'
   ```

2. **Test Endpoints**
   ```bash
   # Use the token from above
   TOKEN="your_jwt_token_here"
   
   # Get transactions
   curl -H "Authorization: Bearer $TOKEN" \
     "http://localhost:5175/api/v1/transactions/CUST001"
   
   # Health check
   curl "http://localhost:5175/health"
   ```

---

## 🎭 Demo & Presentation Guide

### **🚀 Quick Demo Setup**

For presentations and demonstrations, use this workflow:

#### **1️⃣ Complete Environment Setup**
```bash
./deploy.sh      # Deploy full stack (API + Database)
./demo-data.sh   # Populate demo datasets  
./test-platform.sh   # Validate all systems
```

#### **2️⃣ Demo Customer Profiles**

The `demo-data.sh` script creates 8 distinct customer profiles:

| Customer ID | Profile Type | Transaction Characteristics |
|-------------|--------------|---------------------------|
| `CUST001` | Premium Banking Customer | High-value transactions, diverse categories |
| `CUST002` | Young Professional | Tech purchases, dining, entertainment |
| `CUST003` | Family Account Holder | Groceries, utilities, family expenses |
| `EXEC001` | Executive Account | Business expenses, travel, premium services |
| `CORP001` | Corporate Account | Business transactions, bulk payments |
| `STUD001` | Student Account | Small amounts, education, basic necessities |
| `RETR001` | Retirement Account | Healthcare, utilities, conservative spending |
| `BUSI001` | Small Business Owner | Mixed personal/business, varied patterns |

### **🎯 Live Demo Scenarios**

#### **Scenario 1: Multi-Source Data Aggregation**
```bash
# Demonstrate real-time aggregation from 3 banking systems
curl -X POST "http://localhost:5175/api/v1/transactions/DEMO001/refresh" \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json"

# Show the detailed metrics returned:
# - Total transactions fetched across all sources
# - New vs duplicate transactions 
# - Performance timing
# - Source-by-source breakdown
```

#### **Scenario 2: Advanced Query Capabilities**
```bash
# Filter by spending category
curl "http://localhost:5175/api/v1/transactions/CUST001?category=Groceries&pageSize=10" \
  -H "Authorization: Bearer $TOKEN"

# Date range analysis
curl "http://localhost:5175/api/v1/transactions/EXEC001?startDate=2024-10-01&endDate=2024-10-15" \
  -H "Authorization: Bearer $TOKEN"

# High-value transaction filtering
curl "http://localhost:5175/api/v1/transactions/CORP001?minAmount=1000&transactionType=Debit" \
  -H "Authorization: Bearer $TOKEN"
```

#### **Scenario 3: Financial Analytics & Insights**
```bash
# Comprehensive spending summary
curl "http://localhost:5175/api/v1/transactions/CUST003/summary" \
  -H "Authorization: Bearer $TOKEN"

# Returns:
# - Total transaction counts
# - Debit/Credit summaries  
# - Category-wise breakdowns
# - Net financial position
# - Top spending categories with transaction counts
```

### **🎪 Interactive Demo Tips**

1. **Start with Swagger UI** (`http://localhost:5175/swagger`) for visual impact
2. **Show authentication first** - demonstrate JWT security
3. **Highlight the refresh API** - core multi-source aggregation feature
4. **Filter through different customers** - show varied data patterns
5. **Demonstrate categorization** - 150+ merchant codes auto-categorizing
6. **Show performance metrics** - real-time processing speeds
7. **Point out deduplication** - financial data integrity features

### **📊 Demo Talking Points**

- **"Production-Grade Security"**: JWT authentication with role-based permissions
- **"Multi-Source Intelligence"**: Real-time aggregation from CoreBanking, Mobile, ATM systems  
- **"Smart Categorization"**: AI-powered transaction categorization using merchant codes
- **"Enterprise Architecture"**: Clean Architecture + CQRS + Domain-Driven Design
- **"Financial Compliance"**: ACID transactions, deduplication, audit trails
- **"Cloud-Ready"**: Docker containerization, health checks, monitoring

---

## 📚 API Documentation

### Swagger Documentation

The API includes comprehensive Swagger documentation available at:
- **Local**: http://localhost:5175/swagger
- **Interactive**: Test endpoints directly from the browser

### Key Endpoints

| Method | Endpoint | Description | Authentication |
|--------|----------|-------------|----------------|
| `POST` | `/api/v1/auth/login` | Authenticate user | Public |
| `GET` | `/api/v1/auth/me` | Get current user info | JWT Required |
| `GET` | `/api/v1/transactions/{customerId}` | Get customer transactions | JWT Required |
| `POST` | `/api/v1/transactions/{customerId}/refresh` | Refresh transactions | JWT Required |
| `GET` | `/api/v1/transactions/{customerId}/summary` | Get spending summary | JWT Required |
| `GET` | `/health` | API health check | Public |

### Authentication

The API uses JWT (JSON Web Tokens) for authentication with configurable demo user accounts:

#### **Demo Credentials (Development Only)**

Three test accounts are available in the development environment:

| Username | Password | Role | Access Level |
|----------|----------|------|--------------|
| `john.developer` | `Demo@2025` | Developer | transactions.read, transactions.write, transactions.refresh, reports.read |
| `jane.admin` | `Demo@2025` | Admin | Full system access (*.* permissions) |
| `bob.analyst` | `Demo@2025` | Analyst | Read-only (transactions.read, reports.read) |

**Security Note**: Demo users are automatically **disabled in production** environments via configuration.

#### **Getting a Token**

1. **Login** with test credentials:
   ```bash
   curl -X POST "http://localhost:5175/api/v1/auth/login" \
     -H "Content-Type: application/json" \
     -d '{"username":"john.developer","password":"Demo@2025"}'
   ```

   Response:
   ```json
   {
     "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
     "expiresAt": "2025-10-16T15:30:00Z",
     "user": {
       "userId": "USR001",
       "email": "john.developer@financialapp.local",
       "fullName": "John Developer",
       "roles": ["Developer", "TransactionAnalyst"]
     }
   }
   ```

2. **Use the returned JWT** in the `Authorization` header:
   ```bash
   curl -H "Authorization: Bearer <your_jwt_token>" \
     "http://localhost:5175/api/v1/transactions/CUST001"
   ```

#### **Token Management**

- **Expiration**: 15 minutes (configurable in `appsettings.json`)
- **Refresh**: Use the `/api/v1/auth/validate` endpoint to check token status
- **Claims**: User ID, email, roles, and granular permissions included

#### **Customizing Demo Users**

To add or modify demo users, edit `src/TransactionAggregation.API/appsettings.Development.json`:

```json
{
  "DemoUsers": {
    "Enabled": true,
    "Password": "Demo@2025",
    "Users": [
      {
        "Username": "new.user",
        "UserId": "USR004",
        "Email": "new.user@financialapp.local",
        "FullName": "New User",
        "Department": "Your Department",
        "Roles": ["YourRole"],
        "Permissions": ["permission.one", "permission.two"]
      }
    ]
  }
}
```

For production authentication, integrate with:
- LDAP/Active Directory
- OAuth 2.0 providers (Azure AD, Auth0, Okta)
- Custom identity database with hashed passwords

---

## 💻 Development

### Project Structure

```
src/
├── TransactionAggregation.API/          # Web API layer
│   ├── Controllers/                     # API controllers
│   ├── Middleware/                      # Custom middleware
│   ├── Configuration/                   # App configuration classes
│   │   ├── JwtSettings.cs              # JWT configuration
│   │   ├── DemoUsersConfiguration.cs   # Demo user settings
│   │   └── PaginationConfiguration.cs  # Pagination defaults
│   ├── appsettings.json                # Production configuration
│   ├── appsettings.Development.json    # Development settings
│   ├── merchantdata.json               # Merchant simulation data
│   └── Program.cs                       # Application entry point
├── TransactionAggregation.Application/  # Application layer
│   ├── Commands/                        # CQRS commands
│   ├── Queries/                         # CQRS queries  
│   ├── DTOs/                           # Data transfer objects
│   ├── Validators/                      # Input validation
│   └── Behaviours/                      # Cross-cutting concerns
├── TransactionAggregation.Domain/       # Domain layer
│   ├── Entities/                        # Domain entities
│   ├── Enums/                          # Domain enumerations
│   ├── Interfaces/                      # Domain contracts
│   └── Services/                        # Domain services
├── TransactionAggregation.Infrastructure/ # Infrastructure layer
│   ├── Configuration/                   # Infrastructure config
│   │   └── MerchantDataConfiguration.cs # Merchant data models
│   ├── Persistence/                     # Database context
│   ├── Repositories/                    # Data access
│   ├── DataSources/                     # Data source adapters
│   └── DependencyInjection/            # DI configuration
└── TransactionAggregation.Tests/        # Test projects
    ├── Unit/                           # Unit tests
    └── Integration/                     # Integration tests
```

### Configuration Management

The application uses a modern, flexible configuration system:

#### **Configuration Files**

1. **`appsettings.json`** - Production configuration
   - Connection strings
   - JWT settings
   - Rate limiting rules
   - CORS policies
   - Pagination defaults
   - Logging configuration

2. **`appsettings.Development.json`** - Development overrides
   - Demo user accounts (enabled in dev only)
   - Test credentials
   - Enhanced logging levels

3. **`merchantdata.json`** - Merchant simulation data (separate file)
   - Core Banking merchants (10 entries)
   - Mobile Banking merchants (8 entries)
   - ATM Network merchants (5 entries)
   - See `MERCHANTDATA.md` for details

#### **Configuration Classes**

All configuration is strongly-typed using the Options pattern:

```csharp
// JWT Configuration
services.Configure<JwtSettings>(Configuration.GetSection("JwtSettings"));

// Demo Users (Development only)
services.Configure<DemoUsersConfiguration>(Configuration.GetSection("DemoUsers"));

// Pagination Defaults
services.Configure<PaginationConfiguration>(Configuration.GetSection("Pagination"));

// Merchant Data (loaded from separate file)
Configuration.AddJsonFile("merchantdata.json", optional: true, reloadOnChange: true);
services.Configure<MerchantDataConfiguration>(Configuration.GetSection("MerchantData"));
```

#### **Environment-Specific Settings**

- **Production**: Demo users disabled, minimal logging, secure defaults
- **Development**: Demo users enabled, verbose logging, test data
- **Docker**: Environment variables override appsettings

#### **Demo User Accounts**

Three test accounts are available in development:

| Username | Password | Role | Permissions |
|----------|----------|------|-------------|
| `john.developer` | `Demo@2025` | Developer | Full transaction access |
| `jane.admin` | `Demo@2025` | Admin | Full system access |
| `bob.analyst` | `Demo@2025` | Analyst | Read-only access |

**Note**: Demo users are automatically **disabled in production** (configured in `appsettings.json`).

#### **Customizing Configuration**

1. **Merchant Data**: Edit `merchantdata.json` to customize test merchants
2. **Pagination**: Modify `Pagination` section in `appsettings.json`
3. **Demo Users**: Add/remove users in `appsettings.Development.json`
4. **JWT Settings**: Update expiration times, keys, etc. in `JwtSettings`

All configuration uses the strongly-typed Options pattern with `IOptions<T>` dependency injection for type safety and validation.

### Code Quality

The project follows these practices:
- **Clean Architecture** principles
- **SOLID** design principles  
- **Domain-Driven Design** concepts
- **Test-Driven Development** approach
- **Code documentation** and XML comments

### Development Tools

- **IDE**: Visual Studio 2022 / VS Code / JetBrains Rider
- **Database**: pgAdmin 4 for PostgreSQL management
- **API Testing**: Postman, Swagger UI, or curl
- **Logging**: Serilog with structured logging

---

## 🐳 Docker Deployment

### Container Architecture

```
┌─────────────────────────────────────┐
│        Docker Compose Stack        │
├─────────────────────────────────────┤
│  transaction-api:latest             │
│  - .NET 8 Web API                   │
│  - Port: 5175:8080                  │
│  - Health checks enabled            │
├─────────────────────────────────────┤
│  postgres:16-alpine                 │
│  - PostgreSQL database              │
│  - Port: 5432:5432                  │
│  - Persistent volume                │
│  - Health checks enabled            │
└─────────────────────────────────────┘
```

### Docker Commands

```bash
# Build and start all services
docker-compose up -d

# View running containers
docker-compose ps

# View logs
docker-compose logs -f api
docker-compose logs -f postgres

# Stop all services
docker-compose down

# Stop and remove volumes (removes data)
docker-compose down -v

# Rebuild API image
docker-compose build api
```

### Environment Variables

Create a `.env` file in the root directory:

```bash
# Database
POSTGRES_PASSWORD=your_secure_password

# JWT Configuration  
JWT_SECRET_KEY=your-super-secret-key-change-in-production
JWT_ISSUER=https://api.transaction.local
JWT_AUDIENCE=https://api.transaction.local

# Application
ASPNETCORE_ENVIRONMENT=Development
LOG_LEVEL=Information
```

### Database Schema

The application uses Entity Framework Core with PostgreSQL. Key entities include:

- **Transaction**: Core financial transaction entity
- **User**: Authentication and authorization
- **Enums**: TransactionType, Category, DataSource

### Migrations

Database migrations are handled automatically on startup. For manual management:

```bash
# Create new migration
dotnet ef migrations add MigrationName --project src/TransactionAggregation.Infrastructure

# Apply migrations
dotnet ef database update --project src/TransactionAggregation.Infrastructure

# Connect to database (via Docker)
docker exec -it transaction-postgres psql -U postgres -d transaction_aggregation_db
```

---

## 🤝 Contributing

This is a portfolio project demonstrating Clean Architecture and .NET development best practices. 

If you find this project helpful or have suggestions for improvements:

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/improvement`)
3. Commit your changes (`git commit -am 'Add some improvement'`)
4. Push to the branch (`git push origin feature/improvement`)
5. Create a Pull Request

---

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

---

## 📞 Contact

**Developer:** Darren Naidoo  
**Purpose:** Financial Technology Platform Demo  
**Technologies:** .NET 8, Clean Architecture, CQRS, JWT, PostgreSQL, Docker

---

## 🙏 Acknowledgments

- **Clean Architecture** - Robert C. Martin
- **CQRS Pattern** - Greg Young  
- **ASP.NET Core Team** - Microsoft
- **Entity Framework Core** - Microsoft
- **PostgreSQL Community**
- **Docker Community**

Built with modern backend development practices and financial domain expertise.
