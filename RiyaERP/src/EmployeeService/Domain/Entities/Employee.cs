namespace EmployeeService.Domain.Entities;

public class Employee
{
    public int Id { get; set; }
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string Role { get; set; } = "Employee";
    public string Branch { get; set; } = "Mumbai";
    public bool IsDeleted { get; set; }
}
