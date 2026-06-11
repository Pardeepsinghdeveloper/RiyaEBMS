using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using RiyaEBMS.DTO;
using RiyaEBMS.Repos.Entity;

namespace RiyaEBMS.Repos.Controllers
{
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
            var validationResult = await _createValidator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors.Select(e => e.ErrorMessage));
            }

            var result = await _service.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.EntityId }, new ApiResponseDto<EntityDetailsDto>
            {
                Success = true,
                Message = "Entity created successfully.",
                Data = result
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(long id, [FromBody] UpdateEntityRequestDto request)
        {
            if (id != request.EntityId)
            {
                return BadRequest(new { Message = "Entity id mismatch." });
            }

            var validationResult = await _updateValidator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors.Select(e => e.ErrorMessage));
            }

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

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null)
            {
                return NotFound(new { Message = "Entity not found." });
            }

            return Ok(new ApiResponseDto<EntityDetailsDto>
            {
                Success = true,
                Message = "Entity retrieved successfully.",
                Data = result
            });
        }

        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] EntityPagedRequestDto request)
        {
            var result = await _service.SearchAsync(request);
            return Ok(new ApiResponseDto<EntityPagedResponseDto<EntityListDto>>
            {
                Success = true,
                Message = "Entity search completed successfully.",
                Data = result
            });
        }
    }
}

