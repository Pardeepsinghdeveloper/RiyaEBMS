using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using RiyaEBMS.DTO;
using RiyaEBMS.Repos.Office;

namespace RiyaEBMS.Repos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OfficeController : ControllerBase
    {
        private readonly IOfficeService _officeService;
        private readonly IValidator<ERP.CreateOfficeRequestDto> _createValidator;
        private readonly IValidator<ERP.UpdateOfficeRequestDto> _updateValidator;

        public OfficeController(
            IOfficeService officeService,
            IValidator<ERP.CreateOfficeRequestDto> createValidator,
            IValidator<ERP.UpdateOfficeRequestDto> updateValidator)
        {
            _officeService = officeService;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ERP.CreateOfficeRequestDto request)
        {
            var validationResult = await _createValidator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors.Select(e => e.ErrorMessage));
            }

            var result = await _officeService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.OfficeId }, new ERP.ApiResponseDto<ERP.OfficeDetailsDto>
            {
                Success = true,
                Message = "Office created successfully.",
                Data = result
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(long id, [FromBody] ERP.UpdateOfficeRequestDto request)
        {
            if (id != request.OfficeId)
            {
                return BadRequest(new { Message = "Office id mismatch." });
            }

            var validationResult = await _updateValidator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors.Select(e => e.ErrorMessage));
            }

            var updated = await _officeService.UpdateAsync(request);
            if (updated == null)
            {
                return NotFound(new { Message = "Office not found." });
            }

            return Ok(new ERP.ApiResponseDto<ERP.OfficeDetailsDto>
            {
                Success = true,
                Message = "Office updated successfully.",
                Data = updated
            });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            var result = await _officeService.GetByIdAsync(id);
            if (result == null)
            {
                return NotFound(new { Message = "Office not found." });
            }

            return Ok(new ERP.ApiResponseDto<ERP.OfficeDetailsDto>
            {
                Success = true,
                Message = "Office retrieved successfully.",
                Data = result
            });
        }

        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] ERP.PagedRequestDto request)
        {
            var result = await _officeService.SearchAsync(request);
            return Ok(new ERP.ApiResponseDto<ERP.PagedResponseDto<ERP.OfficeListDto>>
            {
                Success = true,
                Message = "Office search completed successfully.",
                Data = result
            });
        }
    }
}

