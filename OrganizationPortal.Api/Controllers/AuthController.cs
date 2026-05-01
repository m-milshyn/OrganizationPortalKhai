using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrganizationPortal.Api.Data;
using OrganizationPortal.Api.Dtos;
using OrganizationPortal.Api.Infrastructure;
using OrganizationPortal.Api.Models;
using OrganizationPortal.Api.Services;

namespace OrganizationPortal.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly OrganizationDbContext _db;
    private readonly AuthService _authService;

    public AuthController(OrganizationDbContext db, AuthService authService)
    {
        _db = db;
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest req, CancellationToken ct)
    {
        var user = await _db.Users.FirstOrDefaultAsync(
            u => u.Username.ToLower() == req.Username.ToLower(), ct);

        if (user is null)
            return NotFound("Користувача не знайдено");

        if (user.PasswordHash != PasswordHasher.Hash(req.Password))
            return Unauthorized();

        return Ok(new AuthResponse(_authService.GenerateToken(user)));
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterRequest req, CancellationToken ct)
    {
        if (await _db.Users.AnyAsync(u => u.Username.ToLower() == req.Username.ToLower(), ct))
            return BadRequest("Ім'я користувача вже зайняте");
        if (await _db.Users.AnyAsync(u => u.Email.ToLower() == req.Email.ToLower(), ct))
            return BadRequest("Email вже використовується");

        var employee = await _db.Employees.FirstOrDefaultAsync(
            e => e.Email.ToLower() == req.Email.ToLower(), ct);

        var user = new AppUser
        {
            Username = req.Username.Trim(),
            Email = req.Email.Trim(),
            PasswordHash = PasswordHasher.Hash(req.Password),
            Role = UserRoles.Employee,
            EmployeeId = employee?.Id,
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync(ct);

        return Ok(new AuthResponse(_authService.GenerateToken(user)));
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<UserProfileResponse>> Me([FromServices] ICurrentUserService currentUser, CancellationToken ct)
    {
        var user = await currentUser.GetCurrentUserAsync(ct);
        if (user is null)
            return Unauthorized();

        return Ok(new UserProfileResponse(
            user.Id,
            user.Username,
            user.Email,
            user.Role,
            user.DepartmentId,
            user.EmployeeId));
    }
}
