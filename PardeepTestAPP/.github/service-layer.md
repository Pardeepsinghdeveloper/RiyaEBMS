# Service Layer Design & Implementation

## Overview

The Service Layer contains business logic and acts as a mediator between Controllers and Repositories. Services handle:
- Data validation and transformation
- Business rule enforcement
- DTO mapping
- Cross-cutting concerns (logging, error handling)
- Orchestration of multiple repositories

## Service Architecture

```
Controller (HTTP Endpoint)
    ↓
Service (Business Logic)
    ├── Validate input
    ├── Transform DTO → Model
    ├── Call Repository
    ├── Apply business rules
    └── Transform Model → DTO
    ↓
Repository (Data Access)
    ↓
Database (PostgreSQL)
```

## Service Interface Design

### IEntityService

**Location:** `Repos/Entity/IEntityService.cs`

```csharp
using System.Threading.Tasks;
using PardeepTestAPP.DTO;

namespace PardeepTestAPP.Repos.Entity
{
    public interface IEntityService
    {
        /// <summary>
        /// Creates a new entity from the provided request DTO.
        /// </summary>
        Task<EntityDetailsDto> CreateAsync(CreateEntityRequestDto request);

        /// <summary>
        /// Updates an existing entity.
        /// </summary>
        Task<EntityDetailsDto?> UpdateAsync(UpdateEntityRequestDto request);

        /// <summary>
        /// Retrieves an entity by ID.
        /// </summary>
        Task<EntityDetailsDto?> GetByIdAsync(long entityId);

        /// <summary>
        /// Searches entities with pagination and filtering.
        /// </summary>
        Task<EntityPagedResponseDto<EntityListDto>> SearchAsync(
            EntityPagedRequestDto request);
    }
}
```

### IOfficeService

**Location:** `Repos/IContracts/IOfficeService.cs`

```csharp
using System.Threading.Tasks;
using PardeepTestAPP.DTO;

namespace PardeepTestAPP.Repos.Office
{
    public interface IOfficeService
    {
        Task<ERP.OfficeDetailsDto> CreateAsync(ERP.CreateOfficeRequestDto request);
        Task<ERP.OfficeDetailsDto?> UpdateAsync(ERP.UpdateOfficeRequestDto request);
        Task<ERP.OfficeDetailsDto?> GetByIdAsync(long officeId);
        Task<ERP.PagedResponseDto<ERP.OfficeListDto>> SearchAsync(
            ERP.PagedRequestDto request);
    }
}
```

## Service Implementation

### EntityService

**Location:** `Repos/Entity/EntityService.cs`

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using PardeepTestAPP.DTO;
using EntityModel = PardeepTestAPP.Repos.Entity.Models.Entity;
using PardeepTestAPP.Repos.IContracts;

namespace PardeepTestAPP.Repos.Entity
{
    public class EntityService : IEntityService
    {
        private readonly IEntityRepository _repository;

        public EntityService(IEntityRepository repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// Creates a new entity with automatic code generation.
        /// </summary>
        public async Task<EntityDetailsDto> CreateAsync(CreateEntityRequestDto request)
        {
            // Step 1: Map DTO to model
            var entity = new EntityModel
            {
                OrganizationId = request.OrganizationId,
                EntityCode = GenerateEntityCode(request.EntityName),
                EntityName = request.EntityName.Trim(),
                EntityShortName = string.IsNullOrWhiteSpace(request.EntityShortName)
                    ? null
                    : request.EntityShortName.Trim(),
                Description = string.IsNullOrWhiteSpace(request.Description)
                    ? null
                    : request.Description.Trim(),
                StatusId = 1,  // Active
                CreatedBy = 1, // TODO: Use actual user ID from claims
                CreatedOn = DateTime.UtcNow
            };

            // Step 2: Call repository
            var created = await _repository.CreateAsync(entity);

            // Step 3: Map back to DTO
            return MapToDetailsDto(created);
        }

        /// <summary>
        /// Updates an existing entity.
        /// </summary>
        public async Task<EntityDetailsDto?> UpdateAsync(UpdateEntityRequestDto request)
        {
            // Step 1: Get existing entity
            var existing = await _repository.GetByIdAsync(request.EntityId);
            if (existing == null)
                return null;

            // Step 2: Update properties
            existing.EntityName = request.EntityName.Trim();
            existing.EntityShortName = string.IsNullOrWhiteSpace(request.EntityShortName)
                ? null
                : request.EntityShortName.Trim();
            existing.Description = string.IsNullOrWhiteSpace(request.Description)
                ? null
                : request.Description.Trim();
            existing.ModifiedBy = 1; // TODO: Use actual user ID
            existing.ModifiedOn = DateTime.UtcNow;

            // Step 3: Call repository
            var updated = await _repository.UpdateAsync(existing);

            // Step 4: Map back to DTO
            return updated == null ? null : MapToDetailsDto(updated);
        }

        /// <summary>
        /// Retrieves an entity by ID.
        /// </summary>
        public async Task<EntityDetailsDto?> GetByIdAsync(long entityId)
        {
            var entity = await _repository.GetByIdAsync(entityId);
            return entity == null ? null : MapToDetailsDto(entity);
        }

        /// <summary>
        /// Searches entities with pagination.
        /// </summary>
        public async Task<EntityPagedResponseDto<EntityListDto>> SearchAsync(
            EntityPagedRequestDto request)
        {
            // Step 1: Normalize page parameters
            var pageNumber = request.PageNumber > 0 ? request.PageNumber : 1;
            var pageSize = request.PageSize > 0 ? request.PageSize : 20;
            var searchText = string.IsNullOrWhiteSpace(request.SearchText)
                ? null
                : request.SearchText.Trim();

            // Step 2: Call repository
            var (items, totalCount) = await _repository.SearchAsync(
                pageNumber, pageSize, searchText);

            // Step 3: Map to DTOs
            return new EntityPagedResponseDto<EntityListDto>
            {
                TotalRecords = totalCount,
                Items = items.Select(MapToListDto).ToList()
            };
        }

        /// <summary>
        /// Maps Entity model to EntityDetailsDto.
        /// </summary>
        private static EntityDetailsDto MapToDetailsDto(EntityModel entity)
        {
            return new EntityDetailsDto
            {
                EntityId = entity.EntityId,
                EntityCode = entity.EntityCode,
                EntityName = entity.EntityName,
                EntityShortName = entity.EntityShortName ?? string.Empty,
                Description = entity.Description ?? string.Empty,
                Status = entity.StatusId == 1 ? "Active" : "Inactive"
            };
        }

        /// <summary>
        /// Maps Entity model to EntityListDto (for list views).
        /// </summary>
        private static EntityListDto MapToListDto(EntityModel entity)
        {
            return new EntityListDto
            {
                EntityId = entity.EntityId,
                EntityCode = entity.EntityCode,
                EntityName = entity.EntityName,
                Status = entity.StatusId == 1 ? "Active" : "Inactive"
            };
        }

        /// <summary>
        /// Generates a unique entity code from entity name.
        /// Format: ENT-{UPPERCASE_NAME}-{TIMESTAMP}
        /// </summary>
        private static string GenerateEntityCode(string entityName)
        {
            if (string.IsNullOrWhiteSpace(entityName))
            {
                return $"ENT-{DateTime.UtcNow:yyyyMMddHHmmss}";
            }

            // Remove special characters, keep only alphanumeric
            var token = Regex.Replace(
                entityName.Trim().ToUpperInvariant(),
                "[^A-Z0-9]+",
                string.Empty);

            // Truncate to 10 characters
            if (token.Length > 10)
            {
                token = token[..10];
            }

            return $"ENT-{token}-{DateTime.UtcNow:yyyyMMddHHmmss}";
        }
    }
}
```

### OfficeService

**Location:** `Repos/Contracts/OfficeService.cs`

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using OfficeModel = PardeepTestAPP.Repos.Office.Models.Office;
using PardeepTestAPP.DTO;
using PardeepTestAPP.Repos.IContracts;

namespace PardeepTestAPP.Repos.Office
{
    public class OfficeService : IOfficeService
    {
        private readonly IOfficeRepository _repository;

        public OfficeService(IOfficeRepository repository)
        {
            _repository = repository;
        }

        public async Task<ERP.OfficeDetailsDto> CreateAsync(ERP.CreateOfficeRequestDto request)
        {
            var office = new OfficeModel
            {
                EntityId = request.EntityId,
                OfficeName = request.OfficeName.Trim(),
                OfficeShortName = request.OfficeShortName.Trim(),
                Description = string.IsNullOrWhiteSpace(request.Description)
                    ? null
                    : request.Description.Trim(),
                OfficeCode = GenerateOfficeCode(request.OfficeName),
                StatusId = 1,
                CreatedBy = 1,
                CreatedOn = DateTime.UtcNow
            };

            var created = await _repository.CreateAsync(office);
            return MapToDetailsDto(created);
        }

        public async Task<ERP.OfficeDetailsDto?> UpdateAsync(ERP.UpdateOfficeRequestDto request)
        {
            var existing = await _repository.GetByIdAsync(request.OfficeId);
            if (existing == null)
                return null;

            existing.OfficeName = request.OfficeName.Trim();
            existing.OfficeShortName = request.OfficeShortName.Trim();
            existing.Description = string.IsNullOrWhiteSpace(request.Description)
                ? null
                : request.Description.Trim();
            existing.ModifiedBy = 1;
            existing.ModifiedOn = DateTime.UtcNow;

            var updated = await _repository.UpdateAsync(existing);
            return updated == null ? null : MapToDetailsDto(updated);
        }

        public async Task<ERP.OfficeDetailsDto?> GetByIdAsync(long officeId)
        {
            var office = await _repository.GetByIdAsync(officeId);
            return office == null ? null : MapToDetailsDto(office);
        }

        public async Task<ERP.PagedResponseDto<ERP.OfficeListDto>> SearchAsync(
            ERP.PagedRequestDto request)
        {
            var pageNumber = request.PageNumber > 0 ? request.PageNumber : 1;
            var pageSize = request.PageSize > 0 ? request.PageSize : 20;
            var searchText = string.IsNullOrWhiteSpace(request.SearchText)
                ? null
                : request.SearchText.Trim();

            var (items, totalCount) = await _repository.SearchAsync(
                pageNumber, pageSize, searchText);

            return new ERP.PagedResponseDto<ERP.OfficeListDto>
            {
                TotalRecords = totalCount,
                Items = items.Select(MapToListDto).ToList()
            };
        }

        private static ERP.OfficeDetailsDto MapToDetailsDto(OfficeModel office)
        {
            return new ERP.OfficeDetailsDto
            {
                OfficeId = office.OfficeId,
                OfficeCode = office.OfficeCode,
                OfficeName = office.OfficeName,
                OfficeShortName = office.OfficeShortName,
                Description = office.Description ?? string.Empty,
                Status = office.StatusId == 1 ? "Active" : "Inactive",
                Addresses = new List<ERP.AddressDto>(),
                Contacts = new List<ERP.ContactDto>()
            };
        }

        private static ERP.OfficeListDto MapToListDto(OfficeModel office)
        {
            return new ERP.OfficeListDto
            {
                OfficeId = office.OfficeId,
                OfficeCode = office.OfficeCode,
                OfficeName = office.OfficeName,
                Status = office.StatusId == 1 ? "Active" : "Inactive"
            };
        }

        private static string GenerateOfficeCode(string officeName)
        {
            if (string.IsNullOrWhiteSpace(officeName))
            {
                return $"OFF-{DateTime.UtcNow:yyyyMMddHHmmss}";
            }

            var token = Regex.Replace(
                officeName.Trim().ToUpperInvariant(),
                "[^A-Z0-9]+",
                string.Empty);

            if (token.Length > 10)
            {
                token = token[..10];
            }

            return $"OFF-{token}-{DateTime.UtcNow:yyyyMMddHHmmss}";
        }
    }
}
```

## DTO Mapping Patterns

### Pattern 1: Single Model to Multiple DTOs

```csharp
// Same entity model, different DTO representations

// For list views - minimal data
public static EntityListDto MapToListDto(EntityModel entity)
{
    return new EntityListDto
    {
        EntityId = entity.EntityId,
        EntityCode = entity.EntityCode,
        EntityName = entity.EntityName
    };
}

// For detail views - full data
public static EntityDetailsDto MapToDetailsDto(EntityModel entity)
{
    return new EntityDetailsDto
    {
        EntityId = entity.EntityId,
        EntityCode = entity.EntityCode,
        EntityName = entity.EntityName,
        EntityShortName = entity.EntityShortName,
        Description = entity.Description,
        Status = entity.StatusId == 1 ? "Active" : "Inactive"
    };
}
```

### Pattern 2: Auto-mapping with Libraries

```csharp
// Using AutoMapper (optional enhancement)
using AutoMapper;

var config = new MapperConfiguration(cfg => 
    cfg.CreateMap<EntityModel, EntityDetailsDto>()
);
var mapper = config.CreateMapper();
var dto = mapper.Map<EntityDetailsDto>(entity);
```

## Business Logic Examples

### Example 1: Automatic Code Generation

```csharp
private static string GenerateEntityCode(string entityName)
{
    if (string.IsNullOrWhiteSpace(entityName))
        return $"ENT-{DateTime.UtcNow:yyyyMMddHHmmss}";

    // Extract alphanumeric characters only
    var token = Regex.Replace(
        entityName.Trim().ToUpperInvariant(),
        "[^A-Z0-9]+",
        string.Empty);

    // Limit to 10 characters
    if (token.Length > 10)
        token = token[..10];

    return $"ENT-{token}-{DateTime.UtcNow:yyyyMMddHHmmss}";
}

// Test Cases:
// Input: "New York Office" → Output: "ENT-NEWYORK-20240604120530"
// Input: "London & Paris" → Output: "ENT-LONDON-20240604120530"
// Input: "" → Output: "ENT-20240604120530"
```

### Example 2: Status-based Logic

```csharp
public async Task<EntityDetailsDto?> UpdateAsync(UpdateEntityRequestDto request)
{
    var existing = await _repository.GetByIdAsync(request.EntityId);
    if (existing == null)
        return null;

    // Apply business rules
    if (existing.StatusId != 1) // If not active
    {
        throw new InvalidOperationException(
            "Cannot update inactive entities");
    }

    // Update
    existing.EntityName = request.EntityName.Trim();
    existing.ModifiedOn = DateTime.UtcNow;

    var updated = await _repository.UpdateAsync(existing);
    return MapToDetailsDto(updated);
}
```

## Error Handling

### Try-Catch in Services

```csharp
public async Task<EntityDetailsDto> CreateAsync(CreateEntityRequestDto request)
{
    try
    {
        var entity = new EntityModel { /* ... */ };
        var created = await _repository.CreateAsync(entity);
        return MapToDetailsDto(created);
    }
    catch (DbUpdateException ex)
    {
        throw new InvalidOperationException(
            "Failed to create entity. Please try again.", ex);
    }
    catch (Exception ex)
    {
        // Log exception
        throw new InvalidOperationException(
            "An unexpected error occurred.", ex);
    }
}
```

## Dependency Injection

In `Startup.cs`:

```csharp
// Register services
services.AddScoped<IEntityService, EntityService>();
services.AddScoped<IOfficeService, OfficeService>();

// Services depend on repositories
services.AddScoped<IEntityRepository, EntityRepository>();
services.AddScoped<IOfficeRepository, OfficeRepository>();
```

## Testing Services

### Unit Test Example

```csharp
[Fact]
public async Task CreateAsync_ShouldGenerateEntityCode()
{
    // Arrange
    var request = new CreateEntityRequestDto
    {
        OrganizationId = 1,
        EntityName = "New Entity"
    };
    var mockRepository = new Mock<IEntityRepository>();
    var service = new EntityService(mockRepository.Object);

    // Act
    var result = await service.CreateAsync(request);

    // Assert
    Assert.NotNull(result);
    Assert.StartsWith("ENT-", result.EntityCode);
}
```

## Best Practices

1. **Single Responsibility**: Each service handles one domain
2. **Dependency Injection**: Receive dependencies via constructor
3. **Async/Await**: Use async methods throughout
4. **DTO Mapping**: Always use DTOs for API contracts
5. **Error Handling**: Throw meaningful exceptions
6. **Validation**: Validate data before calling repository
7. **Logging**: Log important operations
8. **Comments**: Document complex business logic

## Next Steps

1. Review [repository-pattern.md](./repository-pattern.md) to understand data access
2. Check [validators.md](./validators.md) for input validation
3. See [module-architecture.md](./module-architecture.md) for overall design
