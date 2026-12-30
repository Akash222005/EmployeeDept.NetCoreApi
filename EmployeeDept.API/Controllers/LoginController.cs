using EmployeeDept.API.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EmployeeDept.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[AllowAnonymous]
public class LoginController : ControllerBase
{
    private readonly IConfiguration _configuration;

    public LoginController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [HttpPost("Login")]
    public IActionResult Login([FromBody] LoginDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Get username and password from appsettings.json
        var configUsername = _configuration["UserCredentials:Username"];
        var configPassword = _configuration["UserCredentials:Password"];

        // Validate credentials
        if (dto.UserName != configUsername ||
            dto.Password != configPassword)
        {
            return Unauthorized("Invalid username or password");
        }

        // Get JWT configuration
        var jwtKey = _configuration["Jwt:Key"];
        var jwtIssuer = _configuration["Jwt:Issuer"];

        if (string.IsNullOrEmpty(jwtKey) ||
            string.IsNullOrEmpty(jwtIssuer))
        {
            return StatusCode(500, "JWT configuration is missing");
        }

        var expiryMinutes = Convert.ToInt32(
            _configuration["Jwt:ExpiryMinutes"] ?? "60");

        // Create claims
        var claims = new[]
        {
            new Claim(ClaimTypes.Name, dto.UserName),
            new Claim(ClaimTypes.Role, "Admin"),
            new Claim(JwtRegisteredClaimNames.Jti,
                Guid.NewGuid().ToString())
        };

        // Generate JWT token
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtKey));

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);

        var expiry = DateTime.UtcNow.AddMinutes(expiryMinutes);

        var token = new JwtSecurityToken(
            issuer: jwtIssuer,
            claims: claims,
            expires: expiry,
            signingCredentials: credentials);

        var generatedToken =
            new JwtSecurityTokenHandler().WriteToken(token);

        return Ok(new
        {
            token = generatedToken,
            expiration = expiry
        });
    }
}