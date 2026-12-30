using EmployeeDept.API.Dto;
using EmployeeDept.API.DTO;

namespace EmployeeDept.API.Contracts;

public interface IEmployeeService
{
    Task<int> AddAsync(EmployeeDto dto);

    Task<IEnumerable<EmployeeDto>> GetAllAsync();

    Task<EmployeeDto?> GetByIdAsync(int id);

    Task<bool> UpdateAsync(EmployeeDto dto);

    Task<bool> DeleteAsync(int id);
    Task<PagedResultDto<EmployeeDto>> GetAllPagedAsync(
    string? Code,
    string? Name,
    int pageNumber,
    int pageSize);

}
