using EmployeeDept.API.Contracts;
using EmployeeDept.API.Dto;
using EmployeeDept.API.DTO;
using EmployeeDept.Core.Entities;
using AutoMapper;

namespace EmployeeDept.API.Services;

public class DepartmentServices : IDepartmentService
{
    private readonly IDepartmentRepository _repository;
    private readonly IMapper _mapper;

    public DepartmentServices(
        IDepartmentRepository repository,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<int> AddAsync(DepartmentDto dto)
    {
        var entity = _mapper.Map<Department>(dto);

        return await _repository.AddAsync(entity);
    }

    public async Task<IEnumerable<DepartmentDto>> GetAllAsync()
    {
        var items = await _repository.GetAllAsync();

        return _mapper.Map<IEnumerable<DepartmentDto>>(items);
    }

    public async Task<DepartmentDto?> GetByIdAsync(int id)
    {
        var item = await _repository.GetByIdAsync(id);

        return item == null
            ? null
            : _mapper.Map<DepartmentDto>(item);
    }

    public async Task<bool> UpdateAsync(DepartmentDto dto)
    {
        var entity = _mapper.Map<Department>(dto);

        return await _repository.UpdateAsync(entity);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }

    public async Task<PagedResultDto<DepartmentDto>> GetAllPagedAsync(
        string? Code,
        string? Name,
        int pageNumber,
        int pageSize)
    {
        var result = await _repository.GetAllPagedAsync(
            Code, Name, pageNumber, pageSize);

        return new PagedResultDto<DepartmentDto>
        {
            Data = _mapper.Map<IEnumerable<DepartmentDto>>(result.Data),
            TotalRecords = result.TotalRecords
        };
    }
}
