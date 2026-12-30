using EmployeeDept.API.Dto;
using EmployeeDept.API.DTO;
using EmployeeDept.Core.Entities;

namespace EmployeeDept.API.Contracts;

public interface IEmployeeRepository
{
    Task<int> AddAsync(Employee employee);
    Task<IEnumerable<Employee>> GetAllAsync();
    Task<EmployeeDto?> GetByIdAsync(int id);
    Task<bool> UpdateAsync(Employee employee);
    Task<bool> DeleteAsync(int id);
    Task<PagedResultDto<EmployeeDto>> GetAllPagedAsync(
        string? Code,
        string? Name,
        int pageNumber,
        int pageSize);
}
