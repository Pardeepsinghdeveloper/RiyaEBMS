# Repository Pattern Implementation

## Overview

The Repository Pattern provides an abstraction layer between the application and the data source (PostgreSQL). This pattern encapsulates data access logic and promotes testability and maintainability.

## Repository Pattern Benefits

1. **Abstraction**: Hides database-specific implementation
2. **Testability**: Easy to mock for unit tests
3. **Maintainability**: Changes to data access are centralized
4. **Reusability**: Repository logic can be used across multiple services
5. **Single Responsibility**: Data access is isolated from business logic

## Repository Interface Design

### IOfficeRepository

**Location:** `Repos/IContracts/IOfficeRepository.cs`

```csharp
using System.Collections.Generic;
using System.Threading.Tasks;
using OfficeModel = PardeepTestAPP.Repos.Office.Models.Office;

namespace PardeepTestAPP.Repos.IContracts
{
    public interface IOfficeRepository
    {
        Task<OfficeModel?> GetByIdAsync(long officeId);
        Task<OfficeModel> CreateAsync(OfficeModel office);
        Task<OfficeModel?> UpdateAsync(OfficeModel office);
        Task<(List<OfficeModel> Items, long TotalCount)> SearchAsync(
            int pageNumber, int pageSize, string? searchText);
    }
}
```

### IEntityRepository

**Location:** `Repos/IContracts/IEntityRepository.cs`

```csharp
using System.Collections.Generic;
using System.Threading.Tasks;
using EntityModel = PardeepTestAPP.Repos.Entity.Models.Entity;

namespace PardeepTestAPP.Repos.IContracts
{
    public interface IEntityRepository
    {
        Task<EntityModel?> GetByIdAsync(long entityId);
        Task<EntityModel> CreateAsync(EntityModel entity);
        Task<EntityModel?> UpdateAsync(EntityModel entity);
        Task<(List<EntityModel> Items, long TotalCount)> SearchAsync(
            int pageNumber, int pageSize, string? searchText);
    }
}
```

## Repository Implementation

### OfficeRepository

**Location:** `Repos/Contracts/OfficeRepository.cs`

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using OfficeModel = PardeepTestAPP.Repos.Office.Models.Office;
using PardeepTestAPP.Repos.Contexts;
using PardeepTestAPP.Repos.IContracts;

namespace PardeepTestAPP.Repos.Office
{
    public class OfficeRepository : IOfficeRepository
    {
        private readonly OfficeDbContext _db;

        public OfficeRepository(OfficeDbContext db)
        {
            _db = db;
        }

        /// <summary>
        /// Creates a new office in the database.
        /// </summary>
        public async Task<OfficeModel> CreateAsync(OfficeModel office)
        {
            _db.Offices.Add(office);
            await _db.SaveChangesAsync();
            return office;
        }

        /// <summary>
        /// Updates an existing office.
        /// </summary>
        public async Task<OfficeModel?> UpdateAsync(OfficeModel office)
        {
            var existing = await _db.Offices.FindAsync(office.OfficeId);

            if (existing == null)
                return null;

            existing.OfficeName = office.OfficeName;
            existing.OfficeShortName = office.OfficeShortName;
            existing.Description = office.Description;
            existing.StatusId = office.StatusId;
            existing.ModifiedBy = office.ModifiedBy;
            existing.ModifiedOn = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return existing;
        }

        /// <summary>
        /// Retrieves an office by ID.
        /// </summary>
        public async Task<OfficeModel?> GetByIdAsync(long officeId)
        {
            return await _db.Offices
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.OfficeId == officeId);
        }

        /// <summary>
        /// Searches offices with pagination and optional text search.
        /// </summary>
        public async Task<(List<OfficeModel> Items, long TotalCount)> SearchAsync(
            int pageNumber,
            int pageSize,
            string? searchText)
        {
            IQueryable<OfficeModel> query = _db.Offices.AsNoTracking();

            // Apply text filter
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                query = query.Where(x =>
                    x.OfficeName.Contains(searchText) ||
                    x.OfficeShortName.Contains(searchText) ||
                    x.OfficeCode.Contains(searchText));
            }

            // Get total count
            var totalCount = await query.LongCountAsync();

            // Apply pagination
            var items = await query
                .OrderBy(x => x.OfficeName)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }
    }
}
```

### EntityRepository

**Location:** `Repos/Entity/EntityRepository.cs`

```csharp
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using EntityModel = PardeepTestAPP.Repos.Entity.Models.Entity;
using PardeepTestAPP.Repos.Contexts;
using PardeepTestAPP.Repos.IContracts;

namespace PardeepTestAPP.Repos.Entity
{
    public class EntityRepository : IEntityRepository
    {
        private readonly EntityDbContext _db;

        public EntityRepository(EntityDbContext db)
        {
            _db = db;
        }

        public async Task<EntityModel> CreateAsync(EntityModel entity)
        {
            _db.Entities.Add(entity);
            await _db.SaveChangesAsync();
            return entity;
        }

        public async Task<EntityModel?> UpdateAsync(EntityModel entity)
        {
            var existing = await _db.Entities.FindAsync(entity.EntityId);
            if (existing == null)
                return null;

            existing.EntityName = entity.EntityName;
            existing.EntityShortName = entity.EntityShortName;
            existing.Description = entity.Description;
            existing.StatusId = entity.StatusId;
            existing.ModifiedBy = entity.ModifiedBy;
            existing.ModifiedOn = entity.ModifiedOn;

            await _db.SaveChangesAsync();
            return existing;
        }

        public async Task<EntityModel?> GetByIdAsync(long entityId)
        {
            return await _db.Entities
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.EntityId == entityId);
        }

        public async Task<(List<EntityModel> Items, long TotalCount)> SearchAsync(
            int pageNumber,
            int pageSize,
            string? searchText)
        {
            IQueryable<EntityModel> query = _db.Entities.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                query = query.Where(x =>
                    x.EntityName.Contains(searchText) ||
                    (x.EntityShortName != null && x.EntityShortName.Contains(searchText)) ||
                    x.EntityCode.Contains(searchText));
            }

            var totalCount = await query.LongCountAsync();
            var items = await query
                .OrderBy(x => x.EntityName)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }
    }
}
```

## CRUD Operations

### CREATE - CreateAsync()

```csharp
public async Task<OfficeModel> CreateAsync(OfficeModel office)
{
    _db.Offices.Add(office);
    await _db.SaveChangesAsync();
    return office;
}
```

**Usage in Service:**
```csharp
var office = new OfficeModel
{
    EntityId = request.EntityId,
    OfficeName = request.OfficeName,
    OfficeCode = GenerateCode(request.OfficeName),
    StatusId = 1,
    CreatedOn = DateTime.UtcNow
};

var created = await _repository.CreateAsync(office);
```

### READ - GetByIdAsync()

```csharp
public async Task<OfficeModel?> GetByIdAsync(long officeId)
{
    return await _db.Offices
        .AsNoTracking()
        .FirstOrDefaultAsync(x => x.OfficeId == officeId);
}
```

**Key Points:**
- `AsNoTracking()` improves performance for read-only queries
- Returns `null` if not found
- Use `?` for nullable reference types

### UPDATE - UpdateAsync()

```csharp
public async Task<OfficeModel?> UpdateAsync(OfficeModel office)
{
    var existing = await _db.Offices.FindAsync(office.OfficeId);
    
    if (existing == null)
        return null;

    // Update specific properties
    existing.OfficeName = office.OfficeName;
    existing.ModifiedOn = DateTime.UtcNow;

    await _db.SaveChangesAsync();
    return existing;
}
```

**Key Points:**
- Find existing entity first
- Update only necessary properties
- Set modification timestamp
- Call SaveChangesAsync()

### DELETE - (Example)

```csharp
public async Task<bool> DeleteAsync(long officeId)
{
    var office = await _db.Offices.FindAsync(officeId);
    if (office == null)
        return false;

    _db.Offices.Remove(office);
    await _db.SaveChangesAsync();
    return true;
}
```

### SEARCH - SearchAsync()

```csharp
public async Task<(List<OfficeModel> Items, long TotalCount)> SearchAsync(
    int pageNumber,
    int pageSize,
    string? searchText)
{
    IQueryable<OfficeModel> query = _db.Offices.AsNoTracking();

    // Step 1: Apply filters
    if (!string.IsNullOrWhiteSpace(searchText))
    {
        query = query.Where(x =>
            x.OfficeName.Contains(searchText) ||
            x.OfficeCode.Contains(searchText));
    }

    // Step 2: Get total count
    var totalCount = await query.LongCountAsync();

    // Step 3: Apply sorting and pagination
    var items = await query
        .OrderBy(x => x.OfficeName)
        .Skip((pageNumber - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

    return (items, totalCount);
}
```

**Pagination Formula:**
```
Skip = (PageNumber - 1) * PageSize
Take = PageSize

Example: Page 2, 10 items per page
Skip = (2 - 1) * 10 = 10 (skip first 10 items)
Take = 10 (get next 10 items, items 11-20)
```

## Best Practices

### 1. Use async/await for all database operations

```csharp
// ✅ Good
public async Task<OfficeModel?> GetByIdAsync(long id)
{
    return await _db.Offices.FindAsync(id);
}

// ❌ Bad - synchronous blocking
public OfficeModel? GetById(long id)
{
    return _db.Offices.Find(id);
}
```

### 2. Use AsNoTracking() for read-only queries

```csharp
// ✅ Good - better performance
var office = await _db.Offices
    .AsNoTracking()
    .FirstOrDefaultAsync(x => x.OfficeId == id);

// ❌ Bad - unnecessary tracking overhead
var office = await _db.Offices
    .FirstOrDefaultAsync(x => x.OfficeId == id);
```

### 3. Handle null cases properly

```csharp
// ✅ Good
public async Task<OfficeModel?> GetByIdAsync(long id)
{
    return await _db.Offices.FindAsync(id);
}

// In service
var office = await _repository.GetByIdAsync(id);
if (office == null)
    throw new NotFoundException("Office not found");
```

### 4. Use type aliases for clarity

```csharp
// ✅ Good
using OfficeModel = PardeepTestAPP.Repos.Office.Models.Office;

public interface IOfficeRepository
{
    Task<OfficeModel?> GetByIdAsync(long id);
}
```

### 5. Return tuples for complex results

```csharp
// ✅ Good - clear semantics
public async Task<(List<OfficeModel> Items, long TotalCount)> SearchAsync(...)
{
    return (items, totalCount);
}

// Usage
var (offices, total) = await _repository.SearchAsync(...);
```

## Error Handling

### Handling DbUpdateException

```csharp
public async Task<OfficeModel> CreateAsync(OfficeModel office)
{
    try
    {
        _db.Offices.Add(office);
        await _db.SaveChangesAsync();
        return office;
    }
    catch (DbUpdateException ex)
    {
        // Log error
        throw new InvalidOperationException("Failed to create office", ex);
    }
}
```

## Testing Repositories

### Unit Test Example

```csharp
[Fact]
public async Task CreateAsync_ShouldAddOfficeToDatabase()
{
    // Arrange
    var office = new Office { OfficeName = "Main Office" };
    var repository = new OfficeRepository(_mockDbContext);

    // Act
    var result = await repository.CreateAsync(office);

    // Assert
    Assert.NotNull(result);
    Assert.Equal("Main Office", result.OfficeName);
}
```

## Dependency Injection

In `Startup.cs`:

```csharp
// Register DbContext
services.AddDbContext<OfficeDbContext>(options =>
    options.UseNpgsql(Configuration.GetConnectionString("DefaultConnection")));

// Register Repository
services.AddScoped<IOfficeRepository, OfficeRepository>();
```

**Scopes:**
- `Transient`: New instance each time (not recommended for repositories)
- `Scoped`: New instance per HTTP request (recommended)
- `Singleton`: Single instance for app lifetime (not recommended for repositories)

## Next Steps

1. Review [service-layer.md](./service-layer.md) for how services use repositories
2. Check [module-architecture.md](./module-architecture.md) for overall design
3. See [dto-models.md](./dto-models.md) for model structure
