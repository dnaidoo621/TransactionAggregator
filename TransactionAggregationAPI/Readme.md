# Transaction Aggregation API

> **A financial transaction management system built with Clean Architecture, CQRS, and JWT authentication**

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-336791?logo=postgresql)](https://www.postgresql.org/)
[![Docker](https://img.shields.io/badge/Docker-Ready-2496ED?logo=docker)](https://www.docker.com/)
[![License](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

**Author:** Darren Naidoo  
**Date:** October 2025  
**Status:** Development/Portfolio Project

---

## 📋 Table of Contents

- [Overview](#overview)
- [Architecture](#architecture)
- [Technology Stack](#technology-stack)
- [Getting Started](#getting-started)
- [Building and Running](#building-and-running)
- [Testing](#testing)
- [API Documentation](#api-documentation)
- [Development](#development)
- [Docker Deployment](#docker-deployment)
- [Project Structure](#project-structure)
- [Contributing](#contributing)

---

## 🎯 Overview

The **Transaction Aggregation API** is a REST API built to demonstrate Clean Architecture principles, CQRS pattern implementation, and modern .NET 8 development practices. This project serves as a portfolio piece showcasing enterprise-level software development skills.

### Key Features

- **Clean Architecture**: Separation of concerns with distinct layers (Domain, Application, Infrastructure, API)
- **CQRS Pattern**: Command Query Responsibility Segregation using MediatR
- **JWT Authentication**: Secure API access with role-based authorization
- **Entity Framework Core**: Code-first approach with PostgreSQL database
- **Docker Support**: Complete containerization for easy deployment
- **Comprehensive Testing**: Unit and integration tests
- **API Documentation**: Swagger/OpenAPI documentation
- **Structured Logging**: Serilog integration for observability

### Use Cases

This project demonstrates skills relevant to:
- Financial services application development
- Microservices architecture
- API design and security
- Database design and optimization
- DevOps and containerization

---

## 🏗️ Architecture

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

## 🛠️ Technology Stack

### Backend Technologies

| Technology | Version | Purpose |
|------------|---------|---------|
| **.NET** | 8.0 | Runtime framework |
| **ASP.NET Core** | 8.0 | Web API framework |
| **Entity Framework Core** | 8.0 | ORM and database access |
| **MediatR** | 12.2.0 | CQRS pattern implementation |
| **FluentValidation** | 11.9.0 | Request validation |
| **Serilog** | 8.0.0 | Structured logging |
| **Swashbuckle** | 6.5.0 | API documentation |

### Database & Infrastructure

| Technology | Version | Purpose |
|------------|---------|---------|
| **PostgreSQL** | 16 | Primary database |
| **Docker** | Latest | Containerization |
| **Docker Compose** | Latest | Multi-container orchestration |

### Security & Middleware

- **JWT Bearer Authentication** - Secure API access
- **AspNetCoreRateLimit** - Rate limiting protection  
- **CORS** - Cross-origin resource sharing
- **Custom Middleware** - Logging, exception handling

---

## 🚀 Getting Started

### Prerequisites

Before running this project, ensure you have:

- **.NET 8 SDK** - [Download here](https://dotnet.microsoft.com/download)
- **Docker Desktop** - [Download here](https://www.docker.com/products/docker-desktop)
- **Git** - [Download here](https://git-scm.com/downloads)

### Quick Start

1. **Clone the repository**
   ```bash
   git clone https://github.com/DarrenNaidoo_capitec/TransactionAggregator.git
   cd TransactionAggregator/TransactionAggregationAPI
   ```

2. **Start with Docker (Recommended)**
   ```bash
   docker-compose up -d
   ```

3. **Verify the API is running**
   ```bash
   curl http://localhost:5175/health
   ```

4. **Open Swagger Documentation**  
   Navigate to: http://localhost:5175/swagger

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

The API uses JWT (JSON Web Tokens) for authentication:

1. **Login** with test credentials:
   ```json
   {
     "username": "john.developer",
     "password": "Demo@2025"
   }
   ```

2. **Use the returned JWT** in the `Authorization` header:
   ```
   Authorization: Bearer <your_jwt_token>
   ```

---

## 💻 Development

### Project Structure

```
src/
├── TransactionAggregation.API/          # Web API layer
│   ├── Controllers/                     # API controllers
│   ├── Middleware/                      # Custom middleware
│   ├── Configuration/                   # App configuration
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
│   ├── Persistence/                     # Database context
│   ├── Repositories/                    # Data access
│   └── DependencyInjection/            # DI configuration
└── TransactionAggregation.Tests/        # Test projects
    ├── Unit/                           # Unit tests
    └── Integration/                     # Integration tests
```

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
**Purpose:** Portfolio/Interview Project  
**Technologies Demonstrated:** .NET 8, Clean Architecture, CQRS, JWT, PostgreSQL, Docker

---

## 🙏 Acknowledgments

- **Clean Architecture** - Robert C. Martin
- **CQRS Pattern** - Greg Young  
- **ASP.NET Core Team** - Microsoft
- **Entity Framework Core** - Microsoft
- **PostgreSQL Community**
- **Docker Community**

---

**Built with 💻 and ☕ for learning and demonstration purposes**
