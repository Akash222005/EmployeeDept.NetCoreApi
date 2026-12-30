using EmployeeDept.API.Contracts;
using EmployeeDept.API.Dto;
using EmployeeDept.API.DTO;
using EmployeeDept.Core.Entities;
using AutoMapper;

namespace EmployeeDept.API.Services;

public class EmployeeServices : IEmployeeService
{
    private readonly IEmployeeRepository _repository;
    private readonly IMapper _mapper;

    public EmployeeServices(
        IEmployeeRepository repository,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<int> AddAsync(EmployeeDto dto)
    {
        var entity = _mapper.Map<Employee>(dto);

        return await _repository.AddAsync(entity);
    }

    public async Task<IEnumerable<EmployeeDto>> GetAllAsync()
    {
        var items = await _repository.GetAllAsync();

        return _mapper.Map<IEnumerable<EmployeeDto>>(items);
    }

    public async Task<EmployeeDto?> GetByIdAsync(int id)
    {
        var item = await _repository.GetByIdAsync(id);

        return item == null
            ? null
            : _mapper.Map<EmployeeDto>(item);
    }

    public async Task<bool> UpdateAsync(EmployeeDto dto)
    {
        var entity = _mapper.Map<Employee>(dto);

        return await _repository.UpdateAsync(entity);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }

    public async Task<PagedResultDto<EmployeeDto>> GetAllPagedAsync(
        string? Code,
        string? Name,
        int pageNumber,
        int pageSize)
    {
        var result = await _repository.GetAllPagedAsync(
            Code, Name, pageNumber, pageSize);

        return new PagedResultDto<EmployeeDto>
        {
            Data = result.Data,
            TotalRecords = result.TotalRecords
        };
    }
}
