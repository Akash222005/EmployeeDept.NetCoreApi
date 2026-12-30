using AutoMapper;
using EmployeeDept.API.DTO;
using EmployeeDept.Core.Entities;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace EmployeeDept.API.Mapper;

public class DepartmentProfile : Profile
{
    public DepartmentProfile()
    {
        CreateMap<Department, DepartmentDto>().ReverseMap();
    }

}
