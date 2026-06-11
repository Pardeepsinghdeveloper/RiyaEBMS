# DTOs & Models Documentation

## Overview

This document explains the distinction between Models (database entities) and DTOs (Data Transfer Objects), and demonstrates how they're structured in the PardeepTestApp project.

## Key Concepts

### Database Model (Entity)
- Represents database table structure
- Maps directly to PostgreSQL tables
- Contains all database columns
- Used by Entity Framework Core for mapping
- **Location:** `Repos/DTO/` or module-specific `Models/` folder

### Data Transfer Object (DTO)
- API request/response contracts
- Contains only necessary data for specific operations
- Separate from database representation
- Provides data validation rules
- **Location:** `Repos/DTO/Entity.cs` or module-specific files

## Model Structure

### Office Model (Database Entity)

**Location:** `Repos/DTO/Office.cs`

```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PardeepTestAPP.Repos.Office.Models
{
    [Table("office", Schema = "ebm_core")]
    public class Office
    {
        [Key]
        [Column("office_id")]
        public long OfficeId { get; set; }

        [Column("entity_id")]
        public long EntityId { get; set; }

        [Required]
        [StringLength(50)]
        [Column("office_code")]
        public string OfficeCode { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        [Column("office_name")]
        public string OfficeName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Column("office_short_name")]
        public string OfficeShortName { get; set; } = string.Empty;

        [StringLength(1000)]
        [Column("description")]
        public string? Description { get; set; }

        [Column("status_id")]
        public int StatusId { get; set; }

        [Column("created_by")]
        public long CreatedBy { get; set; }

        [Column("created_on")]
        public DateTime CreatedOn { get; set; }

        [Column("modified_by")]
        public long? ModifiedBy { get; set; }

        [Column("modified_on")]
        public DateTime? ModifiedOn { get; set; }

        [Column("approved_by")]
        public long? ApprovedBy { get; set; }

        [Column("approved_on")]
        public DateTime? ApprovedOn { get; set; }
    }
}
```

### Entity Model (Database Entity)

**Location:** `Repos/Entity/Models/Entity.cs`

```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PardeepTestAPP.Repos.Entity.Models
{
    [Table("entity", Schema = "ebm_core")]
    public sealed class Entity
    {
        [Key]
        [Column("entity_id")]
        public long EntityId { get; set; }

        [Column("organization_id")]
        public long OrganizationId { get; set; }

        [Required]
        [StringLength(50)]
        [Column("entity_code")]
        public string EntityCode { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        [Column("entity_name")]
        public string EntityName { get; set; } = string.Empty;

        [StringLength(100)]
        [Column("entity_short_name")]
        public string? EntityShortName { get; set; }

        [StringLength(1000)]
        [Column("description")]
        public string? Description { get; set; }

        [Column("status_id")]
        public int StatusId { get; set; }

        [Column("created_by")]
        public long CreatedBy { get; set; }

        [Column("created_on")]
        public DateTime CreatedOn { get; set; }

        [Column("modified_by")]
        public long? ModifiedBy { get; set; }

        [Column("modified_on")]
        public DateTime? ModifiedOn { get; set; }

        [Column("approved_by")]
        public long? ApprovedBy { get; set; }

        [Column("approved_on")]
        public DateTime? ApprovedOn { get; set; }
    }
}
```

## DTO Structure

### Request DTOs (for POST/PUT operations)

**Location:** `Repos/DTO/Entity.cs`

```csharp
namespace PardeepTestAPP.DTO
{
    /// <summary>
    /// DTO for creating a new entity.
    /// </summary>
    public class CreateEntityRequestDto
    {
        /// <summary>
        /// Organization ID (required, must be > 0)
        /// </summary>
        public long OrganizationId { get; set; }

        /// <summary>
        /// Entity name (required, max 200 chars)
        /// </summary>
        public string EntityName { get; set; } = string.Empty;

        /// <summary>
        /// Short name (optional, max 100 chars)
        /// </summary>
        public string EntityShortName { get; set; } = string.Empty;

        /// <summary>
        /// Description (optional, max 1000 chars)
        /// </summary>
        public string Description { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO for updating an existing entity.
    /// </summary>
    public class UpdateEntityRequestDto
    {
        /// <summary>
        /// Entity ID (required, must be > 0)
        /// </summary>
        public long EntityId { get; set; }

        /// <summary>
        /// Entity name (required, max 200 chars)
        /// </summary>
        public string EntityName { get; set; } = string.Empty;

        /// <summary>
        /// Short name (optional, max 100 chars)
        /// </summary>
        public string EntityShortName { get; set; } = string.Empty;

        /// <summary>
        /// Description (optional, max 1000 chars)
        /// </summary>
        public string Description { get; set; } = string.Empty;
    }
}
```

### Response DTOs (for GET operations)

```csharp
namespace PardeepTestAPP.DTO
{
    /// <summary>
    /// DTO for entity list view (minimal data).
    /// </summary>
    public class EntityListDto
    {
        public long EntityId { get; set; }
        public string EntityCode { get; set; } = string.Empty;
        public string EntityName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO for entity detail view (full data).
    /// </summary>
    public class EntityDetailsDto
    {
        public long EntityId { get; set; }
        public string EntityCode { get; set; } = string.Empty;
        public string EntityName { get; set; } = string.Empty;
        public string EntityShortName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }

    /// <summary>
    /// Paged response containing list of items and total count.
    /// </summary>
    public class EntityPagedResponseDto<T>
    {
        public long TotalRecords { get; set; }
        public List<T> Items { get; set; } = new();
    }
}
```

## Request/Response Flow

### Example: Create Entity

**Step 1: API Request**
```json
POST /api/entity
{
  "organizationId": 1,
  "entityName": "Main Branch",
  "entityShortName": "MB",
  "description": "Main branch office"
}
```

**Step 2: Controller Receives Request DTO**
```csharp
[HttpPost]
public async Task<IActionResult> Create(
    [FromBody] CreateEntityRequestDto request)
```

**Step 3: Validation**
```csharp
var validationResult = await _validator.ValidateAsync(request);
if (!validationResult.IsValid)
    return BadRequest(validationResult.Errors);
```

**Step 4: Service Converts to Model**
```csharp
var entity = new EntityModel
{
    OrganizationId = request.OrganizationId,
    EntityName = request.EntityName.Trim(),
    EntityShortName = request.EntityShortName,
    Description = request.Description,
    EntityCode = GenerateEntityCode(request.EntityName),
    StatusId = 1,
    CreatedOn = DateTime.UtcNow
};

var created = await _repository.CreateAsync(entity);
```

**Step 5: Service Converts Back to DTO**
```csharp
var response = new EntityDetailsDto
{
    EntityId = created.EntityId,
    EntityCode = created.EntityCode,
    EntityName = created.EntityName,
    EntityShortName = created.EntityShortName,
    Description = created.Description,
    Status = "Active"
};
```

**Step 6: API Response**
```json
HTTP/1.1 201 Created
{
  "success": true,
  "message": "Entity created successfully.",
  "data": {
    "entityId": 1,
    "entityCode": "ENT-MAINBRANCH-20240604120530",
    "entityName": "Main Branch",
    "entityShortName": "MB",
    "description": "Main branch office",
    "status": "Active"
  }
}
```

## Data Annotations

### Common Annotations

| Annotation | Purpose | Example |
|-----------|---------|---------|
| `[Table]` | Map to database table | `[Table("entity", Schema = "ebm_core")]` |
| `[Column]` | Map to database column | `[Column("entity_id")]` |
| `[Key]` | Primary key | `[Key]` |
| `[Required]` | Not nullable | `[Required]` |
| `[StringLength]` | Max length | `[StringLength(200)]` |
| `[MaxLength]` | Array/List max length | `[MaxLength(100)]` |
| `[Range]` | Numeric range | `[Range(1, 100)]` |
| `[DataType]` | Data type hint | `[DataType(DataType.EmailAddress)]` |

## Model vs DTO Comparison

| Aspect | Model | DTO |
|--------|-------|-----|
| **Purpose** | Database representation | API contract |
| **Fields** | All database columns | Only needed fields |
| **Sensitive Data** | May contain secrets | Excludes sensitive info |
| **Validation** | EF constraints | FluentValidation |
| **Audit Fields** | CreatedBy, ModifiedBy, etc. | Usually excluded |
| **Relationships** | Foreign keys | Flattened/simplified |
| **Serialization** | Not for API | For JSON responses |

## Example Scenario: User Authentication

### Model (Database)
```csharp
public class User
{
    [Key]
    public long UserId { get; set; }
    
    [Required]
    public string Username { get; set; }
    
    [Required]
    public string PasswordHash { get; set; }  // Sensitive!
    
    public string? Phone { get; set; }
    
    public DateTime CreatedOn { get; set; }
}
```

### Request DTO (Login)
```csharp
public class LoginRequestDto
{
    public string Username { get; set; }
    public string Password { get; set; }
}
```

### Response DTO (Login Success)
```csharp
public class LoginResponseDto
{
    public string AccessToken { get; set; }
    public DateTime ExpiresOn { get; set; }
    public string Username { get; set; }
    // Note: PasswordHash NOT included!
}
```

## Pagination DTOs

```csharp
/// <summary>
/// Request DTO for paginated queries.
/// </summary>
public class EntityPagedRequestDto
{
    /// <summary>
    /// Page number (1-based). Default: 1
    /// </summary>
    public int PageNumber { get; set; }

    /// <summary>
    /// Items per page. Default: 20
    /// </summary>
    public int PageSize { get; set; }

    /// <summary>
    /// Optional search text filter.
    /// </summary>
    public string? SearchText { get; set; }
}

/// <summary>
/// Response DTO for paginated results.
/// </summary>
public class EntityPagedResponseDto<T>
{
    /// <summary>
    /// Total number of records matching the query.
    /// </summary>
    public long TotalRecords { get; set; }

    /// <summary>
    /// Items for the current page.
    /// </summary>
    public List<T> Items { get; set; } = new();
}
```

### Usage Example

```csharp
// Request
GET /api/entity?pageNumber=2&pageSize=10&searchText=branch

// Response
{
  "totalRecords": 35,
  "items": [
    {
      "entityId": 11,
      "entityCode": "ENT-BRANCH2-20240604120530",
      "entityName": "Branch 2",
      "status": "Active"
    },
    // ... 9 more items
  ]
}
```

## API Response Wrapper

```csharp
public class ApiResponseDto<T>
{
    /// <summary>
    /// Indicates successful operation.
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Human-readable message.
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Response data payload.
    /// </summary>
    public T? Data { get; set; }
}
```

### Success Response
```json
{
  "success": true,
  "message": "Entity retrieved successfully.",
  "data": {
    "entityId": 1,
    "entityCode": "ENT-001",
    "entityName": "Main Entity"
  }
}
```

### Error Response
```json
{
  "success": false,
  "message": "Entity not found.",
  "data": null
}
```

## Best Practices

1. **Separate Models and DTOs**: Never expose database models to API
2. **Use meaningful names**: `CreateEntityRequestDto`, not `EntityDTO`
3. **Document properties**: Add XML comments for complex fields
4. **Handle nullability**: Use `?` for optional reference types
5. **Initialize collections**: Use `= new()` for List properties
6. **Exclude sensitive data**: Never include passwords, secrets in DTOs
7. **Provide defaults**: Use `= string.Empty` for required strings
8. **Use validation annotations**: Add `[Required]`, `[StringLength]`
9. **Flatten relationships**: Avoid nested DTOs, use IDs instead
10. **Version DTOs**: Create new DTOs for API changes (v1, v2)

## Nested DTOs Example

**❌ NOT Recommended:**
```csharp
public class EntityDetailsDtoWithNested
{
    public EntityDetailsDto Entity { get; set; }
    public List<AddressDto> Addresses { get; set; }
    public List<ContactDto> Contacts { get; set; }
}
```

**✅ Recommended:**
```csharp
public class EntityDetailsDto
{
    public long EntityId { get; set; }
    public string EntityName { get; set; }
    public long OrganizationId { get; set; }  // Just the ID
    
    // Addresses/Contacts fetched via separate endpoints
}

// GET /api/entity/1 → EntityDetailsDto
// GET /api/entity/1/addresses → List<AddressDto>
// GET /api/entity/1/contacts → List<ContactDto>
```

## Next Steps

1. Review [validators.md](./validators.md) for DTO validation
2. Check [repository-pattern.md](./repository-pattern.md) for model usage
3. See [service-layer.md](./service-layer.md) for DTO mapping patterns
4. Reference [module-architecture.md](./module-architecture.md) for structure overview
