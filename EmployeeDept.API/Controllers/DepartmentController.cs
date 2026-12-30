using Asp.Versioning;
using EmployeeDept.API.Contracts;
using EmployeeDept.API.DTO;
using EmployeeDept.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeDept.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ApiVersion("1.0")]
    [Authorize]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService _service;
        private readonly ILogger<DepartmentController> _logger;

        public DepartmentController(
            IDepartmentService service,
            ILogger<DepartmentController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var data = await _service.GetAllAsync();

                return Ok(new ApiResponse<IEnumerable<DepartmentDto>>
                {
                    Success = true,
                    Message = "Departments retrieved successfully",
                    Data = data
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving departments");

                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Error retrieving departments",
                    Error = new ApiError
                    {
                        Code = "500",
                        Details = ex.Message
                    }
                });
            }
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var department = await _service.GetByIdAsync(id);

                if (department == null)
                {
                    return NotFound(new ApiResponse<string>
                    {
                        Success = false,
                        Message = "Department not found"
                    });
                }

                return Ok(new ApiResponse<DepartmentDto>
                {
                    Success = true,
                    Message = "Department retrieved successfully",
                    Data = department
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving department");

                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Error retrieving department",
                    Error = new ApiError
                    {
                        Code = "500",
                        Details = ex.Message
                    }
                });
            }
        }

        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody] DepartmentDto dto)
        {
            try
            {
                var id = await _service.AddAsync(dto);

                return Ok(new ApiResponse<int>
                {
                    Success = true,
                    Message = "Department created successfully",
                    Data = id
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating department");

                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Error creating department",
                    Error = new ApiError
                    {
                        Code = "500",
                        Details = ex.Message
                    }
                });
            }
        }

        [HttpPut("Update/{id}")]
        public async Task<IActionResult> Update(
            [FromBody] DepartmentDto dto, int id)
        {
            try
            {
                dto.Id = id;

                var updated = await _service.UpdateAsync(dto);

                if (!updated)
                {
                    return NotFound(new ApiResponse<string>
                    {
                        Success = false,
                        Message = "Department not found"
                    });
                }

                return Ok(new ApiResponse<string>
                {
                    Success = true,
                    Message = "Department updated successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating department");

                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Error updating department",
                    Error = new ApiError
                    {
                        Code = "500",
                        Details = ex.Message
                    }
                });
            }
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var deleted = await _service.DeleteAsync(id);

                if (!deleted)
                {
                    return NotFound(new ApiResponse<string>
                    {
                        Success = false,
                        Message = "Department not found"
                    });
                }

                return Ok(new ApiResponse<string>
                {
                    Success = true,
                    Message = "Department deleted successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting department");

                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Error deleting department",
                    Error = new ApiError
                    {
                        Code = "500",
                        Details = ex.Message
                    }
                });
            }
        }

        [HttpGet("GetAllPaged")]
        public async Task<IActionResult> GetAllPaged(
            [FromQuery] string? Code,
            [FromQuery] string? Name,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                var result = await _service.GetAllPagedAsync(
                    Code, Name, pageNumber, pageSize);

                _logger.LogInformation(
                    "Departments retrieved successfully");

                return Ok(new ApiResponse<IEnumerable<DepartmentDto>>
                {
                    Success = true,
                    Message = "Departments retrieved successfully",
                    Data = result.Data,
                    TotalRecords = result.TotalRecords
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving departments");

                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Error retrieving departments",
                    Error = new ApiError
                    {
                        Code = "500",
                        Details = ex.Message
                    }
                });
            }
        }

        [HttpGet("TestException")]
        public IActionResult TestException()
        {
            throw new Exception("This is a test exception");
        }
    }
}

