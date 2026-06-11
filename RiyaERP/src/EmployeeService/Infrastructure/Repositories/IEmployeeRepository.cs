using EmployeeService.Domain.Entities;

namespace EmployeeService.Infrastructure.Repositories;

public interface IEmployeeRepository
{
    Task<Employee?> GetByIdAsync(int id);
    Task<List<Employee>> GetAllAsync();
    Task AddAsync(Employee emp);
    void Update(Employee emp);
}
