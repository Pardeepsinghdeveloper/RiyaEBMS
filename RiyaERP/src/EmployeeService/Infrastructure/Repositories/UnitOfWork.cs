using EmployeeService.Infrastructure.Persistence;

namespace EmployeeService.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly EmployeeDbContext _db;
    private IEmployeeRepository? _employees;

    public UnitOfWork(EmployeeDbContext db) => _db = db;

    public IEmployeeRepository Employees => _employees ??= new EmployeeRepository(_db);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _db.SaveChangesAsync(cancellationToken);
    }
}
