using MediatR;

namespace EmployeeService.Application.Employees.Commands;

public record CreateEmployeeCommand(string FirstName, string LastName, string Role, string Branch) : IRequest<int>;
