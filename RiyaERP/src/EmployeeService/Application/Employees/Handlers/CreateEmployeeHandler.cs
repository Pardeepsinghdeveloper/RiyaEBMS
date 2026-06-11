using MediatR;
using EmployeeService.Domain.Entities;
using EmployeeService.Infrastructure.Persistence;
using EmployeeService.Application.Events;
using System.Text.Json;
using System.Text;

namespace EmployeeService.Application.Employees.Handlers;

public class CreateEmployeeHandler : IRequestHandler<CreateEmployeeCommand, int>
{
    private readonly EmployeeDbContext _db;
    private readonly IRabbitMqPublisher _publisher;

    public CreateEmployeeHandler(EmployeeDbContext db, IRabbitMqPublisher publisher)
    {
        _db = db;
        _publisher = publisher;
    }

    public async Task<int> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
    {
        var entity = new Employee
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Role = request.Role,
            Branch = request.Branch
        };
        _db.Employees.Add(entity);
        await _db.SaveChangesAsync(cancellationToken);

        var evt = new EmployeeCreatedEvent(entity.Id, entity.FirstName, entity.LastName, entity.Role, entity.Branch, DateTime.UtcNow);
        var payload = JsonSerializer.SerializeToUtf8Bytes(evt);
        _publisher.Publish("employee.exchange", "employee.created", payload);

        return entity.Id;
    }
}
