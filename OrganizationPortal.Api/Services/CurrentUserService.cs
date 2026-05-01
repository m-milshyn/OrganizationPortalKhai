using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using OrganizationPortal.Api.Data;
using OrganizationPortal.Api.Models;

namespace OrganizationPortal.Api.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly OrganizationDbContext _db;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor, OrganizationDbContext db)
    {
        _httpContextAccessor = httpContextAccessor;
        _db = db;
    }

    public async Task<AppUser?> GetCurrentUserAsync(CancellationToken ct = default)
    {
        var idClaim = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(idClaim) || !int.TryParse(idClaim, out var userId))
            return null;

        return await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId, ct);
    }
}
