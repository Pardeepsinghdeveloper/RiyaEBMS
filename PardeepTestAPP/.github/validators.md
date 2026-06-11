# FluentValidation Implementation

## Overview

FluentValidation is used to validate request DTOs before they reach the service layer. This ensures data integrity and provides meaningful error messages to API clients.

## Setup

### Installation

FluentValidation is already included in `PardeepTestAPP.csproj`:

```xml
<PackageReference Include="FluentValidation.AspNetCore" Version="11.3.1" />
```

### Dependency Injection

In `Startup.cs`:

```csharp
// Register validators
services.AddScoped<IValidator<CreateEntityRequestDto>, 
    CreateEntityRequestDtoValidator>();
services.AddScoped<IValidator<UpdateEntityRequestDto>, 
    UpdateEntityRequestDtoValidator>();
services.AddScoped<IValidator<ERP.CreateOfficeRequestDto>, 
    CreateOfficeRequestDtoValidator>();
services.AddScoped<IValidator<ERP.UpdateOfficeRequestDto>, 
    UpdateOfficeRequestDtoValidator>();
```

## Validator Design

### CreateEntityRequestDtoValidator

**Location:** `Repos/Validators/Entity/CreateEntityRequestDtoValidator.cs`

```csharp
using FluentValidation;
using PardeepTestAPP.DTO;

namespace PardeepTestAPP.Repos.Validators.Entity
{
    public class CreateEntityRequestDtoValidator : 
        AbstractValidator<CreateEntityRequestDto>
    {
        public CreateEntityRequestDtoValidator()
        {
            // OrganizationId validation
            RuleFor(x => x.OrganizationId)
                .GreaterThan(0)
                .WithMessage("OrganizationId must be greater than zero.");

            // EntityName validation
            RuleFor(x => x.EntityName)
                .NotEmpty()
                .WithMessage("EntityName is required.")
                .MaximumLength(200)
                .WithMessage("EntityName cannot exceed 200 characters.");

            // EntityShortName validation (optional)
            RuleFor(x => x.EntityShortName)
                .MaximumLength(100)
                .WithMessage("EntityShortName cannot exceed 100 characters.");

            // Description validation (optional)
            RuleFor(x => x.Description)
                .MaximumLength(1000)
                .WithMessage("Description cannot exceed 1000 characters.");
        }
    }
}
```

### UpdateEntityRequestDtoValidator

**Location:** `Repos/Validators/Entity/UpdateEntityRequestDtoValidator.cs`

```csharp
using FluentValidation;
using PardeepTestAPP.DTO;

namespace PardeepTestAPP.Repos.Validators.Entity
{
    public class UpdateEntityRequestDtoValidator : 
        AbstractValidator<UpdateEntityRequestDto>
    {
        public UpdateEntityRequestDtoValidator()
        {
            // EntityId validation (required for update)
            RuleFor(x => x.EntityId)
                .GreaterThan(0)
                .WithMessage("EntityId must be greater than zero.");

            // EntityName validation
            RuleFor(x => x.EntityName)
                .NotEmpty()
                .WithMessage("EntityName is required.")
                .MaximumLength(200)
                .WithMessage("EntityName cannot exceed 200 characters.");

            // EntityShortName validation (optional)
            RuleFor(x => x.EntityShortName)
                .MaximumLength(100)
                .WithMessage("EntityShortName cannot exceed 100 characters.");

            // Description validation (optional)
            RuleFor(x => x.Description)
                .MaximumLength(1000)
                .WithMessage("Description cannot exceed 1000 characters.");
        }
    }
}
```

### CreateOfficeRequestDtoValidator

**Location:** `Repos/Validators/Office/CreateOfficeRequestDtoValidator.cs`

```csharp
using FluentValidation;
using PardeepTestAPP.DTO;

namespace PardeepTestAPP.Repos.Validators.Office
{
    public class CreateOfficeRequestDtoValidator : 
        AbstractValidator<ERP.CreateOfficeRequestDto>
    {
        public CreateOfficeRequestDtoValidator()
        {
            RuleFor(x => x.EntityId)
                .GreaterThan(0)
                .WithMessage("EntityId must be greater than zero.");

            RuleFor(x => x.OfficeName)
                .NotEmpty()
                .WithMessage("OfficeName is required.")
                .MaximumLength(200)
                .WithMessage("OfficeName cannot exceed 200 characters.");

            RuleFor(x => x.OfficeShortName)
                .NotEmpty()
                .WithMessage("OfficeShortName is required.")
                .MaximumLength(100)
                .WithMessage("OfficeShortName cannot exceed 100 characters.");

            RuleFor(x => x.Description)
                .MaximumLength(1000)
                .WithMessage("Description cannot exceed 1000 characters.");
        }
    }
}
```

### UpdateOfficeRequestDtoValidator

**Location:** `Repos/Validators/Office/UpdateOfficeRequestDtoValidator.cs`

```csharp
using FluentValidation;
using PardeepTestAPP.DTO;

namespace PardeepTestAPP.Repos.Validators.Office
{
    public class UpdateOfficeRequestDtoValidator : 
        AbstractValidator<ERP.UpdateOfficeRequestDto>
    {
        public UpdateOfficeRequestDtoValidator()
        {
            RuleFor(x => x.OfficeId)
                .GreaterThan(0)
                .WithMessage("OfficeId must be greater than zero.");

            RuleFor(x => x.OfficeName)
                .NotEmpty()
                .WithMessage("OfficeName is required.")
                .MaximumLength(200)
                .WithMessage("OfficeName cannot exceed 200 characters.");

            RuleFor(x => x.OfficeShortName)
                .NotEmpty()
                .WithMessage("OfficeShortName is required.")
                .MaximumLength(100)
                .WithMessage("OfficeShortName cannot exceed 100 characters.");

            RuleFor(x => x.Description)
                .MaximumLength(1000)
                .WithMessage("Description cannot exceed 1000 characters.");
        }
    }
}
```

## Validation Rules

### Common Rules

| Rule | Description | Example |
|------|-------------|---------|
| `NotEmpty()` | Field is required | `RuleFor(x => x.Name).NotEmpty()` |
| `NotNull()` | Reference type required | `RuleFor(x => x.Object).NotNull()` |
| `Length(min, max)` | String length range | `RuleFor(x => x.Name).Length(2, 100)` |
| `MaximumLength(length)` | Maximum string length | `RuleFor(x => x.Name).MaximumLength(200)` |
| `MinimumLength(length)` | Minimum string length | `RuleFor(x => x.Name).MinimumLength(2)` |
| `GreaterThan(value)` | Number greater than | `RuleFor(x => x.Id).GreaterThan(0)` |
| `LessThan(value)` | Number less than | `RuleFor(x => x.Age).LessThan(150)` |
| `Matches(regex)` | Regex pattern | `RuleFor(x => x.Email).Matches(@".*@.*")` |
| `EmailAddress()` | Valid email | `RuleFor(x => x.Email).EmailAddress()` |
| `Must(predicate)` | Custom logic | `RuleFor(x => x.Date).Must(d => d > DateTime.Now)` |

### Advanced Rules

```csharp
// Conditional validation
RuleFor(x => x.Description)
    .NotEmpty()
    .When(x => x.EntityType == "Full")
    .WithMessage("Description is required for Full entity type.");

// Custom validation
RuleFor(x => x.Code)
    .Must(BeUniqueCode)
    .WithMessage("Code must be unique.");

// Cross-property validation
RuleFor(x => x.EndDate)
    .GreaterThan(x => x.StartDate)
    .WithMessage("EndDate must be greater than StartDate.");

private bool BeUniqueCode(string code)
{
    // Check database or list
    return !existingCodes.Contains(code);
}
```

## Controller Integration

### Using Validators in Controllers

```csharp
[ApiController]
[Route("api/[controller]")]
public class EntityController : ControllerBase
{
    private readonly IEntityService _service;
    private readonly IValidator<CreateEntityRequestDto> _createValidator;
    private readonly IValidator<UpdateEntityRequestDto> _updateValidator;

    public EntityController(
        IEntityService service,
        IValidator<CreateEntityRequestDto> createValidator,
        IValidator<UpdateEntityRequestDto> updateValidator)
    {
        _service = service;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateEntityRequestDto request)
    {
        // Step 1: Validate request
        var validationResult = await _createValidator.ValidateAsync(request);
        
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors.Select(e => e.ErrorMessage));
        }

        // Step 2: Valid request, proceed to service
        var result = await _service.CreateAsync(request);
        
        return CreatedAtAction(nameof(GetById), new { id = result.EntityId }, 
            new ApiResponseDto<EntityDetailsDto>
            {
                Success = true,
                Message = "Entity created successfully.",
                Data = result
            });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(long id, 
        [FromBody] UpdateEntityRequestDto request)
    {
        // Step 1: Check ID match
        if (id != request.EntityId)
        {
            return BadRequest(new { Message = "Entity id mismatch." });
        }

        // Step 2: Validate request
        var validationResult = await _updateValidator.ValidateAsync(request);
        
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors.Select(e => e.ErrorMessage));
        }

        // Step 3: Valid request, proceed to service
        var updated = await _service.UpdateAsync(request);
        if (updated == null)
        {
            return NotFound(new { Message = "Entity not found." });
        }

        return Ok(new ApiResponseDto<EntityDetailsDto>
        {
            Success = true,
            Message = "Entity updated successfully.",
            Data = updated
        });
    }
}
```

## Error Response Format

### Successful Validation

**Request:**
```json
{
  "organizationId": 1,
  "entityName": "New Entity",
  "entityShortName": "NE",
  "description": "Test entity"
}
```

**Response:**
```
Status: 201 Created
{
  "success": true,
  "message": "Entity created successfully.",
  "data": {
    "entityId": 1,
    "entityCode": "ENT-NEWENTITY-20240604120530",
    "entityName": "New Entity",
    "status": "Active"
  }
}
```

### Failed Validation

**Request:**
```json
{
  "organizationId": 0,
  "entityName": "",
  "entityShortName": "NEWithAVeryLongNameThatExceeds100Characters"
}
```

**Response:**
```
Status: 400 Bad Request
[
  "OrganizationId must be greater than zero.",
  "EntityName is required.",
  "EntityShortName cannot exceed 100 characters."
]
```

## Custom Validators

### Example: Unique Code Validator

```csharp
public class CreateEntityRequestDtoValidator : 
    AbstractValidator<CreateEntityRequestDto>
{
    private readonly IEntityRepository _repository;

    public CreateEntityRequestDtoValidator(IEntityRepository repository)
    {
        _repository = repository;

        RuleFor(x => x.EntityName)
            .NotEmpty()
            .MustAsync(BeUniqueEntityName)
            .WithMessage("An entity with this name already exists.");
    }

    private async Task<bool> BeUniqueEntityName(string name, 
        CancellationToken cancellationToken)
    {
        // Query database to check uniqueness
        var exists = await _repository.ExistsAsync(name);
        return !exists;
    }
}
```

### Example: Date Range Validator

```csharp
public class DateRangeValidator : AbstractValidator<DateRangeDto>
{
    public DateRangeValidator()
    {
        RuleFor(x => x.StartDate)
            .NotEmpty()
            .WithMessage("Start date is required.");

        RuleFor(x => x.EndDate)
            .NotEmpty()
            .WithMessage("End date is required.")
            .GreaterThan(x => x.StartDate)
            .WithMessage("End date must be after start date.");
    }
}
```

## Testing Validators

### Unit Test Example

```csharp
[Fact]
public async Task Validate_WithValidRequest_ShouldPass()
{
    // Arrange
    var validator = new CreateEntityRequestDtoValidator();
    var request = new CreateEntityRequestDto
    {
        OrganizationId = 1,
        EntityName = "Valid Entity",
        EntityShortName = "VE",
        Description = "Valid description"
    };

    // Act
    var result = await validator.ValidateAsync(request);

    // Assert
    Assert.True(result.IsValid);
    Assert.Empty(result.Errors);
}

[Fact]
public async Task Validate_WithInvalidRequest_ShouldFail()
{
    // Arrange
    var validator = new CreateEntityRequestDtoValidator();
    var request = new CreateEntityRequestDto
    {
        OrganizationId = 0,  // Invalid
        EntityName = "",      // Invalid
        EntityShortName = ""  // OK (optional)
    };

    // Act
    var result = await validator.ValidateAsync(request);

    // Assert
    Assert.False(result.IsValid);
    Assert.NotEmpty(result.Errors);
    Assert.Contains(result.Errors, e => 
        e.PropertyName == "OrganizationId");
    Assert.Contains(result.Errors, e => 
        e.PropertyName == "EntityName");
}
```

## Best Practices

1. **Separate validators by DTO**: One validator per DTO class
2. **Clear error messages**: Use `WithMessage()` for user-friendly messages
3. **Validate early**: Validate at controller level before service
4. **Reuse rules**: Create validator base classes for common patterns
5. **Test validators**: Write unit tests for all validation rules
6. **Document rules**: Add comments for complex validation logic
7. **Keep validators simple**: Complex logic belongs in services
8. **Use Async validation**: For database checks, use `MustAsync()`

## Next Steps

1. Review [dto-models.md](./dto-models.md) for DTO structure
2. Check [service-layer.md](./service-layer.md) for business logic
3. See [module-architecture.md](./module-architecture.md) for overview
