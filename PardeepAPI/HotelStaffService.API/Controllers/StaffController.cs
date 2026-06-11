using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using HotelStaffService.Application.Features.Staff.Commands;
using HotelStaffService.Application.Features.Staff.Queries;
using HotelStaffService.Application.DTOs;

namespace HotelStaffService.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StaffController : ControllerBase
    {
        private readonly IMediator _mediator;
        public StaffController(IMediator mediator) { _mediator = mediator; }

        [HttpPost]
        [Authorize(Policy = "RequireHROrAdmin")]
        public async Task<IActionResult> Create([FromBody] CreateUpdateStaffMemberDto dto)
        {
            var cmd = new CreateStaffCommand { Staff = dto };
            var result = await _mediator.Send(cmd);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpGet]
        [Authorize(Policy = "RequireManagerAdminHR")]
        public async Task<IActionResult> GetList([FromQuery] GetStaffListQuery query)
        {
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("{id}")]
        [Authorize(Policy = "RequireManagerAdminHR")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _mediator.Send(new GetStaffByIdQuery { Id = id });
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "RequireHROrAdmin")]
        public async Task<IActionResult> Update(Guid id, [FromBody] CreateUpdateStaffMemberDto dto)
        {
            var result = await _mediator.Send(new UpdateStaffCommand { Id = id, Staff = dto });
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "RequireAdmin")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _mediator.Send(new DeleteStaffCommand { Id = id });
            return NoContent();
        }
    }
}