using OrganizationPortal.Api.Models;

namespace OrganizationPortal.Api.Services;

public interface ICurrentUserService
{
    Task<AppUser?> GetCurrentUserAsync(CancellationToken ct = default);
}
