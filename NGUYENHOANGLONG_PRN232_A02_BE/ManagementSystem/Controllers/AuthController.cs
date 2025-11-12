using ManagementSystem.repository.Models;
using ManagementSystem.Service.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

public class LoginRequest
{
    public string Email { get; set; }
    public string Password { get; set; }
}
public class LoginResponse
{
    public string Token { get; set; }
    public string Email { get; set; }
    public string Role { get; set; }
}


[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class AuthController : ControllerBase
{
    private readonly ISystemAccountService _accountService;
    private readonly IConfiguration _config;

    public AuthController(ISystemAccountService accountService, IConfiguration configuration)
    {
        _accountService = accountService;
        _config = configuration;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest loginRequest)
    {
        string roleName = null;
        string userEmail = loginRequest.Email;

        var adminEmail = _config["AdminAccount:Email"];
        var adminPassword = _config["AdminAccount:Password"];

        if (userEmail == adminEmail && loginRequest.Password == adminPassword)
        {
            roleName = "Admin";
        }
        else
        {
            var dbAccount = await _accountService.GetAccountByEmailAsync(userEmail);
            if (dbAccount != null && dbAccount.AccountPassword == loginRequest.Password)
            {
                roleName = dbAccount.AccountRole switch
                {
                    1 => "Staff",
                    2 => "Lecturer",
                    _ => "User"
                };
            }
        }

        if (roleName == null)
        {
            return Unauthorized(new ResponseModel<object>
            {
                StatusCode = 401,
                Message = "Email hoặc mật khẩu không chính xác.",
                Data = null
            });
        }

        var token = GenerateJwtToken(userEmail, roleName);

        var responseData = new LoginResponse
        {
            Token = token,
            Email = userEmail,
            Role = roleName
        };

        return Ok(new ResponseModel<object>
        {
            StatusCode = 200,
            Message = "Đăng nhập thành công",
            Data = responseData
        });
    }

    private string GenerateJwtToken(string email, string role)
    {
        var jwtSettings = _config.GetSection("Jwt");
        var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]));
        var credentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, email),
            new Claim(ClaimTypes.Email, email),
            new Claim(ClaimTypes.Role, role),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: DateTime.Now.AddHours(1),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}