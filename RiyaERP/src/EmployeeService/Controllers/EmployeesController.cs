using Microsoft.AspNetCore.Mvc;
using MediatR;
using EmployeeService.Application.Employees.Commands;
using EmployeeService.Application.Employees.Queries;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    private readonly IMediator _mediator;

    public EmployeesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        // For brevity, not implementing pagination here.
        // Would create a GetEmployeesQuery returning paged result.
        return Ok(new { message = "Use /api/employees/{id} or create endpoints with MediatR" });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var result = await _mediator.Send(new GetEmployeeByIdQuery(id));
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateEmployeeCommand cmd, FluentValidation.IValidator<CreateEmployeeCommand>? validator = null)
    {
        if (validator != null)
        {
            var result = await validator.ValidateAsync(cmd);
            if (!result.IsValid) return BadRequest(result.Errors);
        }

        var id = await _mediator.Send(cmd);
        return CreatedAtAction(nameof(Get), new { id }, null);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id)
    {
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        return NoContent();
    }
}
