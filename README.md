# ServiceOrchestrator

A modular .NET 8 platform API supporting tenancy management and future service modules. Built with clean architecture principles, scalable for cloud deployment, and designed for integration with Azure SQL.

## Features

- **Multi-tenant Architecture**: Full tenant management with CRUD operations
- **Clean Architecture**: Domain-driven design with separated layers
- **Swagger/OpenAPI**: Built-in API documentation and testing
- **Azure SQL Ready**: Configured for Azure SQL with connection resilience
- **Extensible**: Designed for adding additional service modules and APIs

## Project Structure

```
src/
├── Core/
│   ├── ServiceOrchestrator.Domain/       # Domain entities and interfaces
│   └── ServiceOrchestrator.Application/  # Application services and DTOs
├── Infrastructure/
│   └── ServiceOrchestrator.Infrastructure/ # Data access and repositories
├── API/
│   └── ServiceOrchestrator.API/          # REST API controllers
└── Shared/
    └── ServiceOrchestrator.Shared/       # Shared utilities and exceptions

tests/
├── ServiceOrchestrator.Domain.Tests/     # Domain layer tests
├── ServiceOrchestrator.Application.Tests/ # Application layer tests
└── ServiceOrchestrator.API.Tests/        # API integration tests
```

## Getting Started

### Prerequisites

- .NET 8.0 SDK
- Azure SQL (optional, uses in-memory database for development)

### Running the API

```bash
cd src/API/ServiceOrchestrator.API
dotnet run
```

The API will be available at `https://localhost:5001` (or `http://localhost:5000`).

Swagger UI is available at the root URL in development mode.

### Running Tests

```bash
dotnet test
```

### Configuration

Configure the database connection in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=your-server.database.windows.net;Database=ServiceOrchestrator;User Id=your-user;Password=your-password;"
  }
}
```

If no connection string is provided, the API uses an in-memory database.

## API Endpoints

### Tenants

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /api/tenants | Get all tenants |
| GET | /api/tenants/active | Get all active tenants |
| GET | /api/tenants/{id} | Get tenant by ID |
| GET | /api/tenants/by-name/{name} | Get tenant by name |
| POST | /api/tenants | Create a new tenant |
| PUT | /api/tenants/{id} | Update a tenant |
| DELETE | /api/tenants/{id} | Delete a tenant |
| POST | /api/tenants/{id}/activate | Activate a tenant |
| POST | /api/tenants/{id}/deactivate | Deactivate a tenant |

## Architecture

This solution follows Clean Architecture principles:

- **Domain Layer**: Contains business entities, value objects, and repository interfaces
- **Application Layer**: Contains application services, DTOs, and business logic
- **Infrastructure Layer**: Contains data access implementation using Entity Framework Core
- **API Layer**: Contains REST API controllers and middleware

## License

This project is licensed under the MIT License.