using AutoMapper;
using EmployeeDept.API.DTO;
using EmployeeDept.Core.Entities;

namespace EmployeeDept.API.Mapper;

public class EmployeeProfile : Profile
{
    public EmployeeProfile()
    {
        CreateMap<Employee, EmployeeDto>().ReverseMap();
    }
}
