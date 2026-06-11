# Database Setup & PostgreSQL Configuration

## Overview

PardeepTestApp uses PostgreSQL as the primary database, with Entity Framework Core as the ORM. The project is configured to connect to Neon (AWS-hosted PostgreSQL) with optional local PostgreSQL support.

## Connection String Configuration

The connection string is stored in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=ep-green-sunset-aoxldvp9-pooler.c-2.ap-southeast-1.aws.neon.tech;Port=5432;Database=eBMS_Riya;Username=neondb_owner;Password=npg_Y7wV6RrSHslh;SSL Mode=Require;Trust Server Certificate=true"
  }
}
```

### Connection String Components

| Component | Description | Example |
|-----------|-------------|---------|
| `Host` | PostgreSQL server address | `ep-green-sunset-aoxldvp9-pooler.c-2.ap-southeast-1.aws.neon.tech` |
| `Port` | Database port | `5432` (default PostgreSQL) |
| `Database` | Database name | `eBMS_Riya` |
| `Username` | Database user | `neondb_owner` |
| `Password` | Database password | `npg_Y7wV6RrSHslh` |
| `SSL Mode` | SSL connection requirement | `Require` (for cloud), `Disable` (local) |

## Local PostgreSQL Setup

### Option 1: Using Neon Cloud (Recommended)

1. Go to https://neon.tech
2. Sign up or log in
3. Create a new project
4. Copy the connection string
5. Update `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=YOUR_NEON_HOST;Port=5432;Database=YOUR_DB;Username=YOUR_USER;Password=YOUR_PASSWORD;SSL Mode=Require"
  }
}
```

### Option 2: Local PostgreSQL

**Windows:**

1. Install PostgreSQL from https://www.postgresql.org/download/windows/
2. During installation, set password for `postgres` user
3. Open pgAdmin or use command line:

```bash
# Connect to PostgreSQL
psql -U postgres

# Create database
CREATE DATABASE eBMS_Riya;

# Create user (optional)
CREATE USER app_user WITH PASSWORD 'secure_password';
GRANT ALL PRIVILEGES ON DATABASE eBMS_Riya TO app_user;
```

4. Update `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=eBMS_Riya;Username=app_user;Password=secure_password;SSL Mode=Disable"
  }
}
```

**macOS/Linux:**

```bash
# Start PostgreSQL
brew services start postgresql  # macOS
# or
sudo service postgresql start   # Linux

# Connect
psql postgres

# Create database and user
CREATE DATABASE eBMS_Riya;
CREATE USER app_user WITH PASSWORD 'secure_password';
GRANT ALL PRIVILEGES ON DATABASE eBMS_Riya TO app_user;

# Connect to the new database
\c eBMS_Riya
```

## Database Schema

### Schemas

The application uses the `ebm_core` schema for core business entities:

```sql
CREATE SCHEMA IF NOT EXISTS ebm_core;
```

### Tables

#### `ebm_core.organization`
```sql
CREATE TABLE ebm_core.organization (
    organization_id BIGSERIAL PRIMARY KEY,
    organization_code VARCHAR(50) UNIQUE NOT NULL,
    organization_name VARCHAR(200) NOT NULL,
    organization_short_name VARCHAR(100),
    description TEXT,
    status_id SMALLINT DEFAULT 1,
    created_by BIGINT,
    created_on TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    modified_by BIGINT,
    modified_on TIMESTAMP,
    approved_by BIGINT,
    approved_on TIMESTAMP
);
```

#### `ebm_core.entity`
```sql
CREATE TABLE ebm_core.entity (
    entity_id BIGSERIAL PRIMARY KEY,
    organization_id BIGINT NOT NULL,
    entity_code VARCHAR(50) UNIQUE NOT NULL,
    entity_name VARCHAR(200) NOT NULL,
    entity_short_name VARCHAR(100),
    description VARCHAR(1000),
    status_id SMALLINT DEFAULT 1,
    created_by BIGINT,
    created_on TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    modified_by BIGINT,
    modified_on TIMESTAMP,
    approved_by BIGINT,
    approved_on TIMESTAMP,
    CONSTRAINT fk_entity_organization FOREIGN KEY (organization_id) 
        REFERENCES ebm_core.organization(organization_id)
);
```

#### `ebm_core.office`
```sql
CREATE TABLE ebm_core.office (
    office_id BIGSERIAL PRIMARY KEY,
    entity_id BIGINT NOT NULL,
    office_code VARCHAR(50) UNIQUE NOT NULL,
    office_name VARCHAR(200) NOT NULL,
    office_short_name VARCHAR(100) NOT NULL,
    description VARCHAR(1000),
    status_id SMALLINT DEFAULT 1,
    created_by BIGINT,
    created_on TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    modified_by BIGINT,
    modified_on TIMESTAMP,
    approved_by BIGINT,
    approved_on TIMESTAMP,
    CONSTRAINT fk_office_entity FOREIGN KEY (entity_id) 
        REFERENCES ebm_core.entity(entity_id)
);
```

## Entity Framework Migrations

### Creating Migrations

When you modify a DbContext model, create a migration:

```bash
cd PardeepTestAPP

# Create migration
dotnet ef migrations add <MigrationName> --project PardeepTestAPP.csproj

# Example
dotnet ef migrations add AddOfficeTable
```

### Applying Migrations

```bash
# Update database with latest migrations
dotnet ef database update

# Update to specific migration
dotnet ef database update AddOfficeTable

# Revert to previous migration
dotnet ef database update <PreviousMigration>
```

### Removing Migrations

```bash
# Remove last migration (if not yet applied to database)
dotnet ef migrations remove
```

## DbContexts

The application has three main DbContexts:

### OfficeDbContext
**Location:** `Repos/Contexts/OfficeDbContext.cs`
```csharp
public class OfficeDbContext : DbContext
{
    public DbSet<Office> Offices { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Office>(entity =>
        {
            entity.ToTable("office", "ebm_core");
            entity.HasKey(x => x.OfficeId);
            // ... property mappings
        });
    }
}
```

### EntityDbContext
**Location:** `Repos/Contexts/EntityDbContext.cs`
```csharp
public class EntityDbContext : DbContext
{
    public DbSet<Entity> Entities { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Entity>(entity =>
        {
            entity.ToTable("entity", "ebm_core");
            // ... property mappings
        });
    }
}
```

### OrganizationDbContext
**Location:** `Repos/Contexts/OrganizationDbContext.cs`
```csharp
public class OrganizationDbContext : DbContext
{
    public DbSet<Organization> Organizations { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Organization>(entity =>
        {
            entity.HasKey(x => x.Id);
            // ... property mappings
        });
    }
}
```

## Dependency Injection Configuration

In `Startup.cs`, DbContexts are registered:

```csharp
services.AddDbContext<OrganizationDbContext>(options =>
    options.UseNpgsql(Configuration.GetConnectionString("DefaultConnection")));

services.AddDbContext<OfficeDbContext>(options =>
    options.UseNpgsql(Configuration.GetConnectionString("DefaultConnection")));

services.AddDbContext<EntityDbContext>(options =>
    options.UseNpgsql(Configuration.GetConnectionString("DefaultConnection")));
```

## Verifying Database Connection

### Using Entity Framework CLI

```bash
# Test connection and list migrations
dotnet ef migrations list

# Get SQL for pending migrations
dotnet ef migrations script
```

### Using psql (Command Line)

```bash
# Connect to database
psql -h <HOST> -U <USERNAME> -d <DATABASE_NAME>

# List tables
\dt ebm_core.*

# Check schema
\dn

# Exit
\q
```

## Backup and Restore

### Backup Database

```bash
# PostgreSQL backup command
pg_dump -h <HOST> -U <USERNAME> -d <DATABASE_NAME> > backup.sql
```

### Restore Database

```bash
# Create new database first
createdb -h <HOST> -U <USERNAME> <NEW_DATABASE_NAME>

# Restore from backup
psql -h <HOST> -U <USERNAME> -d <NEW_DATABASE_NAME> < backup.sql
```

## Common Database Issues

### Issue: "Connection refused"
- Ensure PostgreSQL is running
- Verify connection string (Host, Port, Username, Password)
- Check firewall settings

### Issue: "Database does not exist"
- Create database using the connection string database name
- Run migrations: `dotnet ef database update`

### Issue: "SSL connection error"
- For local PostgreSQL: Set `SSL Mode=Disable`
- For Neon: Ensure `SSL Mode=Require`

## Next Steps

1. Configure your connection string in `appsettings.json`
2. Run migrations: `dotnet ef database update`
3. Verify tables exist in PostgreSQL
4. Start the application: `dotnet run`
