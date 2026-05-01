using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrganizationPortal.Api.Data;
using OrganizationPortal.Api.Dtos;
using OrganizationPortal.Api.Models;
using OrganizationPortal.Api.Services;

namespace OrganizationPortal.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProjectsController : ControllerBase
{
    private readonly OrganizationDbContext _db;
    private readonly ICurrentUserService _currentUser;

    public ProjectsController(OrganizationDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    private async Task<AppUser?> Me(CancellationToken ct) => await _currentUser.GetCurrentUserAsync(ct);

    private bool Admin(AppUser u) => u.Role == UserRoles.Admin;
    private bool Manager(AppUser u) => u.Role == UserRoles.Manager;

    private bool CanAccessProject(AppUser user, int? projectDepartmentId)
    {
        if (Admin(user)) return true;
        if (Manager(user)) return true;
        return false;
    }

    [HttpGet]
    public async Task<ActionResult<List<ProjectResponse>>> GetAll(CancellationToken ct)
    {
        var user = await Me(ct);
        if (user is null) return Unauthorized();

        var query = _db.Projects.AsNoTracking().Include(p => p.Department).AsQueryable();

        var list = await query
            .OrderBy(p => p.Name)
            .Select(p => new ProjectResponse(
                p.Id,
                p.Name,
                p.Description,
                p.Budget,
                p.StartDate,
                p.EndDate,
                p.Status,
                p.DepartmentId,
                p.Department != null ? p.Department.Name : null,
                p.CreatedDate))
            .ToListAsync(ct);

        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProjectResponse>> GetById(int id, CancellationToken ct)
    {
        var user = await Me(ct);
        if (user is null) return Unauthorized();

        var p = await _db.Projects.AsNoTracking().Include(x => x.Department).FirstOrDefaultAsync(x => x.Id == id, ct);
        if (p is null) return NotFound();

        return Ok(new ProjectResponse(
            p.Id,
            p.Name,
            p.Description,
            p.Budget,
            p.StartDate,
            p.EndDate,
            p.Status,
            p.DepartmentId,
            p.Department?.Name,
            p.CreatedDate));
    }

    [HttpPost]
    [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Manager}")]
    public async Task<ActionResult<ProjectResponse>> Create([FromBody] CreateProjectRequest req, CancellationToken ct)
    {
        var user = await Me(ct);
        if (user is null) return Unauthorized();

        var deptId = req.DepartmentId;

        if (!CanAccessProject(user, deptId))
            return Forbid();

        var nextId = (await _db.Projects.MaxAsync(p => (int?)p.Id, ct) ?? 0) + 1;

        var entity = new Project
        {
            Id = nextId,
            Name = req.Name.Trim(),
            Description = req.Description,
            Budget = req.Budget,
            StartDate = req.StartDate,
            EndDate = req.EndDate,
            Status = req.Status.Trim(),
            DepartmentId = deptId,
            CreatedDate = DateTime.UtcNow,
        };
        _db.Projects.Add(entity);
        await _db.SaveChangesAsync(ct);

        var created = await _db.Projects.AsNoTracking().Include(x => x.Department).FirstAsync(x => x.Id == entity.Id, ct);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id },
            new ProjectResponse(created.Id, created.Name, created.Description, created.Budget, created.StartDate, created.EndDate, created.Status, created.DepartmentId, created.Department?.Name, created.CreatedDate));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Manager}")]
    public async Task<ActionResult> Update(int id, [FromBody] UpdateProjectRequest req, CancellationToken ct)
    {
        var user = await Me(ct);
        if (user is null) return Unauthorized();

        var entity = await _db.Projects.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        var deptId = req.DepartmentId;

        if (!CanAccessProject(user, deptId))
            return Forbid();

        entity.Name = req.Name.Trim();
        entity.Description = req.Description;
        entity.Budget = req.Budget;
        entity.StartDate = req.StartDate;
        entity.EndDate = req.EndDate;
        entity.Status = req.Status.Trim();
        entity.DepartmentId = deptId;

        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Manager}")]
    public async Task<ActionResult> Delete(int id, CancellationToken ct)
    {
        var user = await Me(ct);
        if (user is null) return Unauthorized();

        var entity = await _db.Projects.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        _db.Projects.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
