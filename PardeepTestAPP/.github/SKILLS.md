# PardeepTestApp Skills & Architecture Documentation

## Overview

This directory contains comprehensive documentation for the PardeepTestApp project, covering:
- **Setup Instructions** - Local development, database, and build configuration
- **Repository Layer Architecture** - Structure, patterns, and best practices
- **Module Documentation** - Office, Organization, and Entity modules

## Documentation Files

### Setup & Development

1. **[local-development.md](./local-development.md)** - Local development environment setup
   - Prerequisites and installation
   - Project structure
   - Running the application

2. **[database-setup.md](./database-setup.md)** - PostgreSQL database configuration
   - Connection string setup
   - Migrations and schema
   - Neon PostgreSQL (AWS) configuration

### Repository Layer Documentation

3. **[module-architecture.md](./module-architecture.md)** - Overall architecture design
   - Modular structure (Office, Organization, Entity)
   - Naming conventions
   - Folder organization

4. **[repository-pattern.md](./repository-pattern.md)** - Repository layer implementation
   - IRepository interfaces
   - Repository classes
   - CRUD operations pattern

5. **[service-layer.md](./service-layer.md)** - Service layer design
   - IService interfaces
   - Business logic implementation
   - DTO mapping

6. **[validators.md](./validators.md)** - FluentValidation implementation
   - Validator structure
   - Request DTO validation
   - Integration with API endpoints

7. **[dto-models.md](./dto-models.md)** - Data Transfer Objects and Models
   - Model design (database entities)
   - DTO design (API contracts)
   - Mapping patterns

## Quick Start

1. Clone the repository
2. Follow [local-development.md](./local-development.md) for environment setup
3. Configure PostgreSQL connection in [database-setup.md](./database-setup.md)
4. Run `dotnet build` and `dotnet run`

## Technology Stack

- **Framework**: ASP.NET Core 10
- **Database**: PostgreSQL (Neon cloud)
- **ORM**: Entity Framework Core 8
- **Validation**: FluentValidation
- **API**: RESTful with OpenAPI/Swagger

## Module Status

- ✅ **Office Module** - Fully implemented (Controller, Service, Repository, Validators)
- ✅ **Organization Module** - Fully implemented (Controller, Service, Repository)
- ✅ **Entity Module** - Fully implemented (Controller, Service, Repository, Validators)
- 🔄 **Address Module** - In progress
- 🔄 **Contact Module** - In progress
- 🔄 **User & Role Module** - Planned

## Project Structure

```
PardeepTestAPP/
├── Repos/
│   ├── Contexts/              # Shared DbContexts
│   │   ├── OfficeDbContext.cs
│   │   ├── OrganizationDbContext.cs
│   │   └── EntityDbContext.cs
│   ├── Controllers/           # API Endpoints
│   ├── Entity/               # Entity Module
│   ├── Office/               # Office Module
│   ├── Organization/         # Organization Module
│   ├── Contracts/            # Repository & Service Implementations
│   ├── IContracts/           # Repository & Service Interfaces
│   ├── Validators/           # FluentValidation Validators
│   └── DTO/                  # DTOs and Models
├── Startup.cs               # Dependency Injection Configuration
└── Program.cs              # Application Entry Point
```

## Support

For issues or questions:
1. Check the relevant documentation file
2. Review the inline code comments
3. Contact the development team
