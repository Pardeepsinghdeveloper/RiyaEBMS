using AutoMapper;
using EmployeeService.Domain.Entities;
using EmployeeService.Application.Employees.DTOs;
using EmployeeService.Application.Employees.Commands;

namespace EmployeeService.Application.Employees.Profiles;

public class EmployeeProfile : Profile
{
    public EmployeeProfile()
    {
        CreateMap<Employee, EmployeeDto>();
        CreateMap<CreateEmployeeCommand, Employee>();
    }
}
