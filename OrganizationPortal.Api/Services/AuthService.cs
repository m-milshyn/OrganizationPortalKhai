using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using OrganizationPortal.Api.Configuration;
using OrganizationPortal.Api.Models;

namespace OrganizationPortal.Api.Services;

public class AuthService
{
    private readonly AppSettings _settings;
    private readonly JwtSecurityTokenHandler _handler = new();

    public AuthService(IOptions<AppSettings> settings)
    {
        _settings = settings.Value;
    }

    public string GenerateToken(AppUser user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role),
        };

        if (user.DepartmentId is int deptId)
            claims.Add(new Claim("departmentId", deptId.ToString()));
        if (user.EmployeeId is int empId)
            claims.Add(new Claim("employeeId", empId.ToString()));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.SecretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddMinutes(_settings.JwtExpiryMinutes);

        var token = new JwtSecurityToken(
            claims: claims,
            expires: expires,
            signingCredentials: creds);

        return _handler.WriteToken(token);
    }
}
