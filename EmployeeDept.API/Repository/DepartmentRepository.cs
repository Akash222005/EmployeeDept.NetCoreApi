
using EmployeeDept.API.Data;
using EmployeeDept.API.Dto;
using EmployeeDept.Core.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using EmployeeDept.API.Contracts;
using System.Data;

namespace EmployeeDept.API.Repository;

public class DepartmentRepository : IDepartmentRepository
{
    private readonly AppDbContext _dbContext;

    public DepartmentRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<int> AddAsync(Department department)
    {
        var result = await _dbContext.Database.ExecuteSqlRawAsync(
            @"EXEC sp_Department_Insert
                @Code,
                @Name,
                @Description,
                @IsActive,
                @CreatedBy",

            new SqlParameter("@Code", department.Code),
            new SqlParameter("@Name", department.Name),
            new SqlParameter("@Description",
                (object?)department.Description ?? DBNull.Value),
            new SqlParameter("@IsActive", department.IsActive),
            new SqlParameter("@CreatedBy", department.CreatedBy)
        );

        return result;
    }

    public async Task<bool> UpdateAsync(Department department)
    {
        var affectedRows = await _dbContext.Database.ExecuteSqlRawAsync(
            @"EXEC sp_Department_Update
                @Id,
                @Code,
                @Name,
                @Description,
                @IsActive,
                @UpdatedBy",

            new SqlParameter("@Id", department.Id),
            new SqlParameter("@Code", department.Code),
            new SqlParameter("@Name", department.Name),
            new SqlParameter("@Description",
                (object?)department.Description ?? DBNull.Value),
            new SqlParameter("@IsActive", department.IsActive),
            new SqlParameter("@UpdatedBy",
                (object?)department.UpdatedBy ?? DBNull.Value)
        );

        return affectedRows > 0;
    }

    public async Task<Department?> GetByIdAsync(int id)
    {
        var departments = await _dbContext.Departments
            .FromSqlRaw(
                "EXEC sp_Department_GetById @Id",
                new SqlParameter("@Id", id))
            .AsNoTracking()
            .ToListAsync();

        return departments.FirstOrDefault();
    }

    public async Task<IEnumerable<Department>> GetAllAsync()
    {
        return await _dbContext.Departments
            .FromSqlRaw("EXEC sp_Department_GetAll")
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var affectedRows = await _dbContext.Database.ExecuteSqlRawAsync(
            "EXEC dbo.sp_Department_Delete @Id, @UpdatedBy",
            new SqlParameter("@Id", id),
            new SqlParameter("@UpdatedBy", "Admin")
        );

        return affectedRows > 0;
    }

    public async Task<PagedResultDto<Department>> GetAllPagedAsync(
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

        command.CommandText = "sp_Department_GetAllPaged";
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

        var items = new List<Department>();

        while (await reader.ReadAsync())
        {
            items.Add(new Department
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                Code = reader.GetString(reader.GetOrdinal("Code")),
                Name = reader.GetString(reader.GetOrdinal("Name")),
                Description = reader.IsDBNull(reader.GetOrdinal("Description"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("Description")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                CreatedBy = reader.GetString(reader.GetOrdinal("CreatedBy")),
                CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
                UpdatedBy = reader.IsDBNull(reader.GetOrdinal("UpdatedBy"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("UpdatedBy")),
                UpdatedDate = reader.IsDBNull(reader.GetOrdinal("UpdatedDate"))
                    ? null
                    : reader.GetDateTime(reader.GetOrdinal("UpdatedDate"))
            });
        }

        await reader.NextResultAsync();

        int totalRecords = 0;

        if (await reader.ReadAsync())
        {
            totalRecords = reader.GetInt32(0);
        }

        return new PagedResultDto<Department>
        {
            Data = items,
            TotalRecords = totalRecords
        };
    }
}
