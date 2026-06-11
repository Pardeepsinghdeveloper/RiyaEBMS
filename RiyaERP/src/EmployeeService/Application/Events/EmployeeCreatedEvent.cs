namespace EmployeeService.Application.Events;

public record EmployeeCreatedEvent(int Id, string FirstName, string LastName, string Role, string Branch, DateTime CreatedAt);
