using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrganizationPortal.Api.Data;
using OrganizationPortal.Api.Dtos;
using OrganizationPortal.Api.Models;

namespace OrganizationPortal.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DepartmentsController : ControllerBase
{
    private readonly OrganizationDbContext _db;

    public DepartmentsController(OrganizationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<DepartmentResponse>>> GetAll(CancellationToken ct)
    {
        var list = await _db.Departments.AsNoTracking()
            .OrderBy(d => d.Name)
            .Select(d => new DepartmentResponse(
                d.Id,
                d.Name,
                d.Budget,
                d.CreatedDate,
                d.IsActive,
                d.Description,
                d.Location,
                d.LastModifiedDate))
            .ToListAsync(ct);
        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DepartmentResponse>> GetById(int id, CancellationToken ct)
    {
        var d = await _db.Departments.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (d is null)
            return NotFound();

        return Ok(new DepartmentResponse(
            d.Id,
            d.Name,
            d.Budget,
            d.CreatedDate,
            d.IsActive,
            d.Description,
            d.Location,
            d.LastModifiedDate));
    }

    [HttpPost]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<ActionResult<DepartmentResponse>> Create([FromBody] CreateDepartmentRequest req, CancellationToken ct)
    {
        var nextId = (await _db.Departments.MaxAsync(d => (int?)d.Id, ct) ?? 0) + 1;

        var entity = new Department
        {
            Id = nextId,
            Name = req.Name.Trim(),
            Budget = req.Budget,
            CreatedDate = DateTime.UtcNow,
            IsActive = req.IsActive,
            Description = req.Description,
            Location = req.Location,
            LastModifiedDate = DateTime.UtcNow,
        };
        _db.Departments.Add(entity);
        await _db.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, new DepartmentResponse(
            entity.Id,
            entity.Name,
            entity.Budget,
            entity.CreatedDate,
            entity.IsActive,
            entity.Description,
            entity.Location,
            entity.LastModifiedDate));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<ActionResult> Update(int id, [FromBody] UpdateDepartmentRequest req, CancellationToken ct)
    {
        var entity = await _db.Departments.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null)
            return NotFound();

        entity.Name = req.Name.Trim();
        entity.Budget = req.Budget;
        entity.IsActive = req.IsActive;
        entity.Description = req.Description;
        entity.Location = req.Location;
        entity.LastModifiedDate = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<ActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = await _db.Departments.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null)
            return NotFound();

        _db.Departments.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
