using EmployeeDept.API.Contracts;
using EmployeeDept.API.Data;
using EmployeeDept.API.Dto;
using EmployeeDept.API.DTO;
using EmployeeDept.Core.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Data.Common;

namespace EmployeeDept.API.Repository;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly AppDbContext _dbContext;

    public EmployeeRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<int> AddAsync(Employee employee)
    {
        var result = await _dbContext.Database.ExecuteSqlRawAsync(
            @"EXEC sp_Employee_Insert
                @Code,
                @Name,
                @Email,
                @Mobile,
                @Salary,
                @JoiningDate,
                @DepartmentId,
                @IsActive,
                @CreatedBy",

            new SqlParameter("@Code", employee.Code),
            new SqlParameter("@Name", employee.Name),
            new SqlParameter("@Email", employee.Email),
            new SqlParameter("@Mobile",
                (object?)employee.Mobile ?? DBNull.Value),
            new SqlParameter("@Salary", employee.Salary),
            new SqlParameter("@JoiningDate", employee.JoiningDate),
            new SqlParameter("@DepartmentId", employee.DepartmentId),
            new SqlParameter("@IsActive", employee.IsActive),
            new SqlParameter("@CreatedBy", employee.CreatedBy)
        );

        return result;
    }

    public async Task<bool> UpdateAsync(Employee employee)
    {
        var affectedRows = await _dbContext.Database.ExecuteSqlRawAsync(
            @"EXEC sp_Employee_Update
                @Id,
                @Code,
                @Name,
                @Email,
                @Mobile,
                @Salary,
                @JoiningDate,
                @DepartmentId,
                @IsActive,
                @UpdatedBy",

            new SqlParameter("@Id", employee.Id),
            new SqlParameter("@Code", employee.Code),
            new SqlParameter("@Name", employee.Name),
            new SqlParameter("@Email", employee.Email),
            new SqlParameter("@Mobile",
                (object?)employee.Mobile ?? DBNull.Value),
            new SqlParameter("@Salary", employee.Salary),
            new SqlParameter("@JoiningDate", employee.JoiningDate),
            new SqlParameter("@DepartmentId", employee.DepartmentId),
            new SqlParameter("@IsActive", employee.IsActive),
            new SqlParameter("@UpdatedBy",
                (object?)employee.UpdatedBy ?? DBNull.Value)
        );

        return affectedRows > 0;
    }

    public async Task<EmployeeDto?> GetByIdAsync(int id)
    {
        using var connection = _dbContext.Database.GetDbConnection();

        if (connection.State != ConnectionState.Open)
        {
            await connection.OpenAsync();
        }

        using var command = connection.CreateCommand();

        command.CommandText = "sp_Employee_GetById";
        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add(new SqlParameter("@Id", id));

        using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
        {
            return null;
        }

        return MapEmployee(reader);
    }

    public async Task<IEnumerable<Employee>> GetAllAsync()
    {
        return await _dbContext.Employees
            .FromSqlRaw("EXEC sp_Employee_GetAll")
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var affectedRows = await _dbContext.Database.ExecuteSqlRawAsync(
            "EXEC sp_Employee_Delete @Id,@UpdatedBy",
            new SqlParameter("@Id", id),
            new SqlParameter("@UpdatedBy", "Admin"));

        return affectedRows > 0;
    }

    public async Task<PagedResultDto<EmployeeDto>> GetAllPagedAsync(
        string? Code,
        string? Name,
        int pageNumber,
        int pageSize)
    {
        using var connection = _dbContext.Database.GetDbConnection();

        if (connection.State != ConnectionState.Open)
        {
            await connection.OpenAsync();
        }

        using var command = connection.CreateCommand();

        command.CommandText = "sp_Employee_GetAllPaged";
        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add(
            new SqlParameter("@Code", (object?)Code ?? DBNull.Value));

        command.Parameters.Add(
            new SqlParameter("@Name", (object?)Name ?? DBNull.Value));

        command.Parameters.Add(
            new SqlParameter("@PageNumber", pageNumber));

        command.Parameters.Add(
            new SqlParameter("@PageSize", pageSize));

        using var reader = await command.ExecuteReaderAsync();

        var items = new List<EmployeeDto>();

        while (await reader.ReadAsync())
        {
            items.Add(MapEmployee(reader));
        }

        await reader.NextResultAsync();

        int totalRecords = 0;

        if (await reader.ReadAsync())
        {
            totalRecords = reader.GetInt32(0);
        }

        return new PagedResultDto<EmployeeDto>
        {
            Data = items,
            TotalRecords = totalRecords
        };
    }

    private static EmployeeDto MapEmployee(DbDataReader reader)
    {
        return new EmployeeDto
        {
            Id = reader.GetInt32(reader.GetOrdinal("Id")),
            Code = reader.GetString(reader.GetOrdinal("Code")),
            Name = reader.GetString(reader.GetOrdinal("Name")),
            Email = reader.GetString(reader.GetOrdinal("Email")),

            Mobile = reader.IsDBNull(reader.GetOrdinal("Mobile"))
                ? null
                : reader.GetString(reader.GetOrdinal("Mobile")),

            Salary = reader.GetDecimal(reader.GetOrdinal("Salary")),
            JoiningDate = reader.GetDateTime(reader.GetOrdinal("JoiningDate")),
            DepartmentId = reader.GetInt32(reader.GetOrdinal("DepartmentId")),
            DepartmentName = reader.GetString(reader.GetOrdinal("DepartmentName")),
            IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
            CreatedBy = reader.GetString(reader.GetOrdinal("CreatedBy")),
            CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate")),

            UpdatedBy = reader.IsDBNull(reader.GetOrdinal("UpdatedBy"))
                ? null
                : reader.GetString(reader.GetOrdinal("UpdatedBy")),

            UpdatedDate = reader.IsDBNull(reader.GetOrdinal("UpdatedDate"))
                ? null
                : reader.GetDateTime(reader.GetOrdinal("UpdatedDate"))
        };
    }
}
