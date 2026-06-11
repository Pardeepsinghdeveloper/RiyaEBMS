# Module Architecture & Design

## Overview

PardeepTestApp follows a modular architecture with layered separation of concerns. Each business domain (Office, Organization, Entity) is organized as a complete module with its own Models, Repository, Service, and API endpoints.

## Architecture Layers

```
┌─────────────────────────────────────┐
│     HTTP Requests (REST API)        │
└──────────────┬──────────────────────┘
               │
┌──────────────▼──────────────────────┐
│    Controllers (API Endpoints)      │
│  - OfficeController                 │
│  - OrganizationController           │
│  - EntityController                 │
└──────────────┬──────────────────────┘
               │
┌──────────────▼──────────────────────┐
│    Validators (FluentValidation)    │
│  - Request DTO validation           │
└──────────────┬──────────────────────┘
               │
┌──────────────▼──────────────────────┐
│  Service Layer (Business Logic)     │
│  - OfficeService (IOfficeService)   │
│  - EntityService (IEntityService)   │
└──────────────┬──────────────────────┘
               │
┌──────────────▼──────────────────────┐
│  Repository Layer (Data Access)     │
│  - OfficeRepository (IOfficeRepository)
│  - EntityRepository (IEntityRepository)
└──────────────┬──────────────────────┘
               │
┌──────────────▼──────────────────────┐
│   DbContext (Entity Framework)      │
│  - OfficeDbContext                  │
│  - EntityDbContext                  │
│  - OrganizationDbContext            │
└──────────────┬──────────────────────┘
               │
┌──────────────▼──────────────────────┐
│      PostgreSQL Database            │
│     (ebm_core schema)               │
└─────────────────────────────────────┘
```

## Folder Structure

```
PardeepTestAPP/Repos/
├── Contexts/                           # Shared DbContexts
│   ├── OfficeDbContext.cs
│   ├── OrganizationDbContext.cs
│   └── EntityDbContext.cs
│
├── Controllers/                        # API Endpoints
│   ├── OfficeController.cs
│   ├── OrganizationController.cs
│   ├── EntityController.cs
│   └── ...
│
├── Office/                             # Office Module
│   ├── IOfficeService.cs              # Service Interface
│   └── OfficeService.cs               # Service Implementation
│
├── Entity/                             # Entity Module
│   ├── Models/
│   │   └── Entity.cs                  # Entity Model
│   ├── IEntityService.cs              # Service Interface
│   └── EntityService.cs               # Service Implementation
│
├── Organization/                       # Organization Module
│   └── ... (similar structure)
│
├── Contracts/                          # Repository & Service Implementations
│   ├── OfficeRepository.cs
│   ├── OfficeService.cs
│   ├── EntityRepository.cs
│   ├── EntityService.cs
│   ├── OrganizationRepository.cs
│   └── ...
│
├── IContracts/                         # Interfaces
│   ├── IOfficeRepository.cs
│   ├── IOfficeService.cs
│   ├── IEntityRepository.cs
│   ├── IOrganizationRepository.cs
│   └── ...
│
├── Validators/                         # FluentValidation Rules
│   ├── Office/
│   │   ├── CreateOfficeRequestDtoValidator.cs
│   │   └── UpdateOfficeRequestDtoValidator.cs
│   ├── Entity/
│   │   ├── CreateEntityRequestDtoValidator.cs
│   │   └── UpdateEntityRequestDtoValidator.cs
│   └── ...
│
├── DTO/                                # Data Transfer Objects & Models
│   ├── Office.cs                       # Office Model
│   ├── Entity.cs                       # Entity DTOs & Models
│   ├── Organization.cs                 # Organization Model
│   ├── ERP.cs                          # Legacy DTOs
│   └── ...
│
├── Models/ (in each module folder)
│   ├── Office.cs
│   ├── Entity.cs
│   └── Organization.cs
│
└── DatabaseModel/                      # Additional database models (if needed)
```

## Module Components

### 1. Models (Database Entities)

**Location:** `Repos/DTO/` or module-specific `Models/` folder

```csharp
[Table("office", Schema = "ebm_core")]
public class Office
{
    [Key]
    [Column("office_id")]
    public long OfficeId { get; set; }

    [Column("entity_id")]
    public long EntityId { get; set; }

    [Required]
    [StringLength(200)]
    [Column("office_name")]
    public string OfficeName { get; set; } = string.Empty;

    // ... other properties
}
```

**Characteristics:**
- Mapped to database tables via `[Table]` and `[Column]` attributes
- Use data annotations for validation and constraints
- Match PostgreSQL table structure exactly

### 2. DTOs (Data Transfer Objects)

**Location:** `Repos/DTO/Entity.cs` (or module-specific)

```csharp
public class CreateOfficeRequestDto
{
    public long EntityId { get; set; }
    public string OfficeName { get; set; } = string.Empty;
    public string OfficeShortName { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class OfficeDetailsDto
{
    public long OfficeId { get; set; }
    public string OfficeCode { get; set; } = string.Empty;
    public string OfficeName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}
```

**Characteristics:**
- Define API request/response contracts
- Separate from database models
- Contain only necessary fields for specific operations

### 3. Repository Pattern

**Interface:** `Repos/IContracts/IOfficeRepository.cs`

```csharp
public interface IOfficeRepository
{
    Task<OfficeModel?> GetByIdAsync(long officeId);
    Task<OfficeModel> CreateAsync(OfficeModel office);
    Task<OfficeModel?> UpdateAsync(OfficeModel office);
    Task<(List<OfficeModel> Items, long TotalCount)> SearchAsync(
        int pageNumber, int pageSize, string? searchText);
}
```

**Implementation:** `Repos/Contracts/OfficeRepository.cs`

```csharp
public class OfficeRepository : IOfficeRepository
{
    private readonly OfficeDbContext _db;

    public OfficeRepository(OfficeDbContext db)
    {
        _db = db;
    }

    public async Task<OfficeModel> CreateAsync(OfficeModel office)
    {
        _db.Offices.Add(office);
        await _db.SaveChangesAsync();
        return office;
    }

    // ... other CRUD methods
}
```

**Responsibilities:**
- Direct database access via DbContext
- CRUD operations
- Query building and filtering
- Transaction management

### 4. Service Layer

**Interface:** `Repos/Entity/IEntityService.cs`

```csharp
public interface IEntityService
{
    Task<EntityDetailsDto> CreateAsync(CreateEntityRequestDto request);
    Task<EntityDetailsDto?> UpdateAsync(UpdateEntityRequestDto request);
    Task<EntityDetailsDto?> GetByIdAsync(long entityId);
    Task<EntityPagedResponseDto<EntityListDto>> SearchAsync(
        EntityPagedRequestDto request);
}
```

**Implementation:** `Repos/Entity/EntityService.cs`

```csharp
public class EntityService : IEntityService
{
    private readonly IEntityRepository _repository;

    public EntityService(IEntityRepository repository)
    {
        _repository = repository;
    }

    public async Task<EntityDetailsDto> CreateAsync(CreateEntityRequestDto request)
    {
        var entity = new EntityModel
        {
            EntityName = request.EntityName.Trim(),
            EntityCode = GenerateEntityCode(request.EntityName),
            StatusId = 1,
            CreatedOn = DateTime.UtcNow
        };

        var created = await _repository.CreateAsync(entity);
        return MapToDetailsDto(created);
    }

    private static EntityDetailsDto MapToDetailsDto(EntityModel entity)
    {
        return new EntityDetailsDto
        {
            EntityId = entity.EntityId,
            EntityCode = entity.EntityCode,
            EntityName = entity.EntityName,
            Status = entity.StatusId == 1 ? "Active" : "Inactive"
        };
    }
}
```

**Responsibilities:**
- Business logic implementation
- Data validation
- DTO mapping
- Cross-cutting concerns (logging, error handling)

### 5. API Controllers

**Location:** `Repos/Controllers/EntityController.cs`

```csharp
[ApiController]
[Route("api/[controller]")]
public class EntityController : ControllerBase
{
    private readonly IEntityService _service;
    private readonly IValidator<CreateEntityRequestDto> _validator;

    public EntityController(
        IEntityService service,
        IValidator<CreateEntityRequestDto> validator)
    {
        _service = service;
        _validator = validator;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateEntityRequestDto request)
    {
        var result = await _service.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = result.EntityId }, 
            new ApiResponseDto<EntityDetailsDto>
            {
                Success = true,
                Message = "Entity created successfully.",
                Data = result
            });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(long id)
    {
        var result = await _service.GetByIdAsync(id);
        if (result == null)
            return NotFound();

        return Ok(new ApiResponseDto<EntityDetailsDto>
        {
            Success = true,
            Data = result
        });
    }

    // ... other endpoints
}
```

**Responsibilities:**
- Accept HTTP requests
- Validate input via FluentValidation
- Call service layer
- Return HTTP responses

### 6. Validators

**Location:** `Repos/Validators/Entity/`

```csharp
public class CreateEntityRequestDtoValidator : AbstractValidator<CreateEntityRequestDto>
{
    public CreateEntityRequestDtoValidator()
    {
        RuleFor(x => x.OrganizationId)
            .GreaterThan(0)
            .WithMessage("OrganizationId must be greater than zero.");

        RuleFor(x => x.EntityName)
            .NotEmpty()
            .MaximumLength(200)
            .WithMessage("EntityName is required and cannot exceed 200 characters.");
    }
}
```

**Characteristics:**
- Fluent validation rules
- Custom error messages
- Reusable validation logic

## Dependency Injection

In `Startup.cs`, dependencies are registered:

```csharp
// DbContexts
services.AddDbContext<EntityDbContext>(options =>
    options.UseNpgsql(Configuration.GetConnectionString("DefaultConnection")));

// Repositories
services.AddScoped<IEntityRepository, EntityRepository>();

// Services
services.AddScoped<IEntityService, EntityService>();

// Validators
services.AddScoped<IValidator<CreateEntityRequestDto>, 
    CreateEntityRequestDtoValidator>();
```

**Scopes:**
- `AddTransient`: New instance each time
- `AddScoped`: New instance per HTTP request (recommended for repositories)
- `AddSingleton`: Single instance for application lifetime

## Data Flow Example: Create Entity

```
1. HTTP POST /api/entity
   ↓
2. EntityController.Create(CreateEntityRequestDto)
   ↓
3. Validate request with CreateEntityRequestDtoValidator
   ↓
4. EntityService.CreateAsync()
   - Generate EntityCode
   - Map DTO to EntityModel
   - Call EntityRepository.CreateAsync()
   ↓
5. EntityRepository.CreateAsync()
   - Add entity to DbSet
   - Call SaveChangesAsync()
   - Return created entity
   ↓
6. EntityService maps back to EntityDetailsDto
   ↓
7. Controller returns 201 Created with response DTO
   ↓
8. HTTP Response with created entity data
```

## Naming Conventions

| Component | Convention | Example |
|-----------|-----------|---------|
| Model Class | Singular, PascalCase | `Office`, `Entity` |
| DTO Class | With suffix (Request/Response) | `CreateOfficeRequestDto`, `OfficeDetailsDto` |
| Interface | With `I` prefix | `IOfficeRepository`, `IOfficeService` |
| Implementation | Without prefix | `OfficeRepository`, `OfficeService` |
| Controller | Plural, `Controller` suffix | `OfficeController`, `EntitiesController` |
| DbContext | Model name + `DbContext` suffix | `OfficeDbContext`, `EntityDbContext` |
| Validator | Request/Model + `Validator` suffix | `CreateOfficeRequestDtoValidator` |
| Method (async) | Action + `Async` suffix | `CreateAsync()`, `GetByIdAsync()` |
| Method (sync) | PascalCase | `GenerateEntityCode()`, `MapToDetailsDto()` |

## Best Practices

1. **Single Responsibility**: Each class has one reason to change
2. **Dependency Injection**: Use interfaces for loose coupling
3. **Async/Await**: Use async methods for I/O operations
4. **DTOs**: Always use DTOs for API contracts
5. **Validation**: Validate at service and controller layers
6. **Error Handling**: Consistent error responses
7. **Logging**: Add logging for debugging and monitoring
8. **Testing**: Create unit tests for services and repositories

## Next Steps

1. Read [repository-pattern.md](./repository-pattern.md) for implementation details
2. Review [service-layer.md](./service-layer.md) for business logic patterns
3. Check [validators.md](./validators.md) for validation setup
4. See [dto-models.md](./dto-models.md) for data structure definitions
