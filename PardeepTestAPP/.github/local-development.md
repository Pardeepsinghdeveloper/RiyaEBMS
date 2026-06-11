# Local Development Setup Guide

## Prerequisites

- **Operating System**: Windows 10/11, macOS, or Linux
- **.NET SDK**: .NET 10 or higher
- **Database**: PostgreSQL 14+ (or use Neon cloud-hosted PostgreSQL)
- **Git**: For version control
- **Visual Studio Code** or **Visual Studio 2022**: Recommended IDE

### Installation Steps

#### 1. Install .NET SDK

**Windows:**
```powershell
# Using winget (recommended)
winget install Microsoft.DotNet.SDK.10

# Or download from https://dotnet.microsoft.com/download
```

**macOS:**
```bash
# Using Homebrew
brew install dotnet

# Or download from https://dotnet.microsoft.com/download
```

**Linux:**
```bash
# Ubuntu/Debian
sudo apt-get install dotnet-sdk-10

# Or follow platform-specific instructions
```

Verify installation:
```bash
dotnet --version  # Should show 10.x.x
```

#### 2. Install PostgreSQL (Optional - can use cloud PostgreSQL)

**Windows:**
- Download from https://www.postgresql.org/download/windows/
- Run installer with default settings
- Remember the superuser password

**macOS:**
```bash
brew install postgresql
brew services start postgresql
```

**Linux (Ubuntu/Debian):**
```bash
sudo apt-get update
sudo apt-get install postgresql postgresql-contrib
sudo service postgresql start
```

#### 3. Clone the Repository

```bash
git clone https://github.com/your-org/PardeepTestAPP.git
cd PardeepTestAPP
```

## Project Structure Overview

```
PardeepTestAPP/
├── PardeepTestAPP/              # Main application
│   ├── Startup.cs              # Dependency Injection Setup
│   ├── Program.cs              # Application Entry Point
│   ├── Repos/
│   │   ├── Contexts/           # EF Core DbContexts
│   │   ├── Controllers/        # API Endpoints
│   │   ├── Contracts/          # Repository & Service Implementations
│   │   ├── IContracts/         # Repository & Service Interfaces
│   │   ├── Validators/         # FluentValidation Rules
│   │   ├── DTO/                # Data Transfer Objects
│   │   ├── Entity/             # Entity Module
│   │   ├── Office/             # Office Module
│   │   └── Organization/       # Organization Module
│   ├── appsettings.json        # Configuration
│   └── appsettings.Development.json
├── PardeepTestAPP.Tests/       # Unit Tests
└── .github/                    # Documentation & Workflows
```

## Building the Project

### 1. Restore Dependencies

```bash
dotnet restore
```

This downloads all NuGet packages defined in `PardeepTestAPP.csproj`.

### 2. Build the Project

```bash
# Debug build
dotnet build

# Release build
dotnet build -c Release
```

### 3. Run the Application

```bash
# From project root
dotnet run --project PardeepTestAPP/PardeepTestAPP.csproj

# Or navigate into the project folder
cd PardeepTestAPP
dotnet run
```

The application will start on `https://localhost:5001` (or similar).

## Configuration

### appsettings.json

Located at `PardeepTestAPP/appsettings.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  },
  "ConnectionStrings": {
    "DefaultConnection": "Host=YOUR_HOST;Port=5432;Database=eBMS_Riya;Username=USER;Password=PASSWORD;SSL Mode=Require"
  }
}
```

### appsettings.Development.json

For development-specific settings:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug"
    }
  }
}
```

## Running Tests

```bash
# Run all tests
dotnet test

# Run specific test file
dotnet test PardeepTestAPP.Tests/OfficeControllerTests.cs

# Run with coverage
dotnet test /p:CollectCoverage=true
```

## Common Issues & Troubleshooting

### Issue: "Connection refused" for database

**Solution:**
- Verify PostgreSQL is running: `psql --version`
- Check connection string in `appsettings.json`
- For Neon: Ensure SSL Mode is set to "Require"

### Issue: "Npgsql package vulnerability" warning

**Note:** This is a known dependency warning. The project is functional despite this warning. Update when a patch version is available.

### Issue: Port already in use (5001)

**Solution:**
```bash
# Use custom port
dotnet run -- --urls "https://localhost:5002"
```

## Running with Watch Mode

For automatic recompilation during development:

```bash
dotnet watch run
```

This will restart the application whenever you save a file.

## IDE Setup

### Visual Studio Code

1. Install extensions:
   - C# Dev Kit
   - REST Client (for API testing)
   - Thunder Client or Postman

2. Open workspace:
   ```bash
   code .
   ```

### Visual Studio 2022

1. Open `PardeepTestAPP.slnx`
2. Build solution (Ctrl+Shift+B)
3. Run with F5

## Database Migration (First Time Setup)

See [database-setup.md](./database-setup.md) for detailed migration instructions.

## Next Steps

1. Read [module-architecture.md](./module-architecture.md) to understand the project structure
2. Review [repository-pattern.md](./repository-pattern.md) for development patterns
3. Check [database-setup.md](./database-setup.md) for database configuration
4. Start exploring the API endpoints in the Controllers folder
