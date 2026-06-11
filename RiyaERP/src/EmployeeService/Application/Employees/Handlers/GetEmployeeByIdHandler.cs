using MediatR;
using EmployeeService.Application.Employees.Queries;
using EmployeeService.Domain.Entities;
using EmployeeService.Infrastructure.Repositories;

namespace EmployeeService.Application.Employees.Handlers;

public class GetEmployeeByIdHandler : IRequestHandler<GetEmployeeByIdQuery, Employee?>
{
    private readonly IUnitOfWork _uow;

    public GetEmployeeByIdHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<Employee?> Handle(GetEmployeeByIdQuery request, CancellationToken cancellationToken)
    {
        return await _uow.Employees.GetByIdAsync(request.Id);
    }
}
