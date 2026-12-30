using EmployeeDept.API.Dto;
using EmployeeDept.Core.Entities;

namespace EmployeeDept.API.Contracts;

public interface IDepartmentRepository
{
    Task<int> AddAsync(Department department);

    Task<IEnumerable<Department>> GetAllAsync();

    Task<Department?> GetByIdAsync(int id);

    Task<bool> UpdateAsync(Department department);

    Task<bool> DeleteAsync(int id);
    Task<PagedResultDto<Department>> GetAllPagedAsync(
    string? Code,
    string? Name,
    int pageNumber,
    int pageSize);
}
