using MediatR;
using EmployeeService.Domain.Entities;

namespace EmployeeService.Application.Employees.Queries;

public record GetEmployeeByIdQuery(int Id) : IRequest<Employee?>;
