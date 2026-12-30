using EmployeeDept.API.Dto;
using EmployeeDept.API.DTO;

namespace EmployeeDept.API.Contracts;

public interface IDepartmentService
{
    Task<int> AddAsync(DepartmentDto dto);

    Task<IEnumerable<DepartmentDto>> GetAllAsync();

    Task<DepartmentDto?> GetByIdAsync(int id);

    Task<bool> UpdateAsync(DepartmentDto dto);

    Task<bool> DeleteAsync(int id);
    Task<PagedResultDto<DepartmentDto>> GetAllPagedAsync(
    string? Code,
    string? Name,
    int pageNumber,
    int pageSize);
}
