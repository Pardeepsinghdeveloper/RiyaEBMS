using EmployeeService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using EmployeeService.Infrastructure.Persistence;

namespace EmployeeService.Infrastructure.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly EmployeeDbContext _db;
    public EmployeeRepository(EmployeeDbContext db) => _db = db;

    public async Task AddAsync(Employee emp)
    {
        await _db.Employees.AddAsync(emp);
    }

    public async Task<List<Employee>> GetAllAsync()
    {
        return await _db.Employees.Where(e => !e.IsDeleted).ToListAsync();
    }

    public async Task<Employee?> GetByIdAsync(int id)
    {
        return await _db.Employees.FindAsync(id);
    }

    public void Update(Employee emp)
    {
        _db.Employees.Update(emp);
    }
}
