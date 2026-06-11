namespace EmployeeService.Infrastructure.Repositories;

public interface IUnitOfWork
{
    IEmployeeRepository Employees { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
