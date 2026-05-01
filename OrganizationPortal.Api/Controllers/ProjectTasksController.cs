using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrganizationPortal.Api.Data;
using OrganizationPortal.Api.Dtos;
using OrganizationPortal.Api.Models;
using OrganizationPortal.Api.Services;

namespace OrganizationPortal.Api.Controllers;

[ApiController]
[Route("api/tasks")]
[Authorize]
public class ProjectTasksController : ControllerBase
{
    private readonly OrganizationDbContext _db;
    private readonly ICurrentUserService _currentUser;

    public ProjectTasksController(OrganizationDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    private Task<AppUser?> Me(CancellationToken ct) => _currentUser.GetCurrentUserAsync(ct);

    private static bool IsAdmin(AppUser u) => u.Role == UserRoles.Admin;
    private static bool IsManager(AppUser u) => u.Role == UserRoles.Manager;

    private async Task<ProjectTask?> LoadTaskTracked(int id, CancellationToken ct) =>
        await _db.Tasks.Include(t => t.Project).FirstOrDefaultAsync(t => t.Id == id, ct);

    private static bool CanAccessTask(AppUser user, ProjectTask t)
    {
        if (IsAdmin(user)) return true;
        if (IsManager(user)) return true;
        if (user.Role == UserRoles.Employee) return true;
        return false;
    }

    private static ProjectTaskResponse Map(ProjectTask t) =>
        new(
            t.Id,
            t.Title,
            t.Description,
            t.Priority,
            t.Status,
            t.CreatedDate,
            t.StartDate,
            t.DueDate,
            t.CompletedDate,
            t.ProjectId,
            t.Project.Name,
            t.AssignedEmployeeId,
            t.AssignedEmployee == null
                ? null
                : $"{t.AssignedEmployee.FirstName} {t.AssignedEmployee.LastName}");

    [HttpGet]
    public async Task<ActionResult<List<ProjectTaskResponse>>> GetAll(CancellationToken ct)
    {
        var user = await Me(ct);
        if (user is null) return Unauthorized();

        var query = _db.Tasks.AsNoTracking()
            .Include(t => t.Project)
            .Include(t => t.AssignedEmployee)
            .AsQueryable();

        var list = await query.OrderByDescending(t => t.CreatedDate).ToListAsync(ct);
        return Ok(list.Select(Map).ToList());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProjectTaskResponse>> GetById(int id, CancellationToken ct)
    {
        var user = await Me(ct);
        if (user is null) return Unauthorized();

        var t = await _db.Tasks.AsNoTracking()
            .Include(x => x.Project)
            .Include(x => x.AssignedEmployee)
            .FirstOrDefaultAsync(x => x.Id == id, ct);
        if (t is null) return NotFound();

        if (!CanAccessTask(user, t))
            return Forbid();

        return Ok(Map(t));
    }

    [HttpPost]
    [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Manager}")]
    public async Task<ActionResult<ProjectTaskResponse>> Create([FromBody] CreateProjectTaskRequest req, CancellationToken ct)
    {
        var user = await Me(ct);
        if (user is null) return Unauthorized();

        var project = await _db.Projects.FirstOrDefaultAsync(p => p.Id == req.ProjectId, ct);
        if (project is null) return BadRequest("Проєкт не знайдено");

        var nextId = (await _db.Tasks.MaxAsync(t => (int?)t.Id, ct) ?? 0) + 1;

        var entity = new ProjectTask
        {
            Id = nextId,
            Title = req.Title.Trim(),
            Description = req.Description,
            Priority = req.Priority.Trim(),
            Status = req.Status.Trim(),
            CreatedDate = DateTime.UtcNow,
            StartDate = req.StartDate,
            DueDate = req.DueDate,
            ProjectId = req.ProjectId,
            AssignedEmployeeId = req.AssignedEmployeeId,
        };

        _db.Tasks.Add(entity);
        await _db.SaveChangesAsync(ct);

        var created = await _db.Tasks.AsNoTracking()
            .Include(x => x.Project)
            .Include(x => x.AssignedEmployee)
            .FirstAsync(x => x.Id == entity.Id, ct);

        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, Map(created));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Manager}")]
    public async Task<ActionResult> Update(int id, [FromBody] UpdateProjectTaskRequest req, CancellationToken ct)
    {
        var user = await Me(ct);
        if (user is null) return Unauthorized();

        var entity = await LoadTaskTracked(id, ct);
        if (entity is null) return NotFound();

        if (!CanAccessTask(user, entity))
            return Forbid();

        var project = await _db.Projects.FirstOrDefaultAsync(p => p.Id == req.ProjectId, ct);
        if (project is null) return BadRequest("Проєкт не знайдено");

        entity.Title = req.Title.Trim();
        entity.Description = req.Description;
        entity.Priority = req.Priority.Trim();
        entity.Status = req.Status.Trim();
        entity.StartDate = req.StartDate;
        entity.DueDate = req.DueDate;
        entity.CompletedDate = req.CompletedDate;
        entity.ProjectId = req.ProjectId;
        entity.AssignedEmployeeId = req.AssignedEmployeeId;

        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Manager}")]
    public async Task<ActionResult> PatchStatus(int id, [FromBody] UpdateTaskStatusRequest req, CancellationToken ct)
    {
        var user = await Me(ct);
        if (user is null) return Unauthorized();

        var entity = await LoadTaskTracked(id, ct);
        if (entity is null) return NotFound();

        if (!CanAccessTask(user, entity))
        {
            return Forbid();
        }

        entity.Status = req.Status.Trim();
        if (entity.Status.Equals("Завершено", StringComparison.OrdinalIgnoreCase) && entity.CompletedDate is null)
            entity.CompletedDate = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Manager}")]
    public async Task<ActionResult> Delete(int id, CancellationToken ct)
    {
        var user = await Me(ct);
        if (user is null) return Unauthorized();

        var entity = await LoadTaskTracked(id, ct);
        if (entity is null) return NotFound();

        if (!CanAccessTask(user, entity))
            return Forbid();

        _db.Tasks.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
