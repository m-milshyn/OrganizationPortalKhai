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
public class PositionsController : ControllerBase
{
    private readonly OrganizationDbContext _db;

    public PositionsController(OrganizationDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<List<PositionResponse>>> GetAll(CancellationToken ct)
    {
        var list = await _db.Positions.AsNoTracking()
            .OrderBy(p => p.Title)
            .Select(p => new PositionResponse(
                p.Id,
                p.Title,
                p.Description,
                p.MinSalary,
                p.MaxSalary,
                p.CreatedDate,
                p.IsActive))
            .ToListAsync(ct);
        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PositionResponse>> GetById(int id, CancellationToken ct)
    {
        var p = await _db.Positions.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (p is null) return NotFound();
        return Ok(new PositionResponse(p.Id, p.Title, p.Description, p.MinSalary, p.MaxSalary, p.CreatedDate, p.IsActive));
    }

    [HttpPost]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<ActionResult<PositionResponse>> Create([FromBody] CreatePositionRequest req, CancellationToken ct)
    {
        var nextId = (await _db.Positions.MaxAsync(p => (int?)p.Id, ct) ?? 0) + 1;

        var entity = new Position
        {
            Id = nextId,
            Title = req.Title.Trim(),
            Description = req.Description,
            MinSalary = req.MinSalary,
            MaxSalary = req.MaxSalary,
            CreatedDate = DateTime.UtcNow,
            IsActive = req.IsActive,
        };
        _db.Positions.Add(entity);
        await _db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id },
            new PositionResponse(entity.Id, entity.Title, entity.Description, entity.MinSalary, entity.MaxSalary, entity.CreatedDate, entity.IsActive));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<ActionResult> Update(int id, [FromBody] UpdatePositionRequest req, CancellationToken ct)
    {
        var entity = await _db.Positions.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();
        entity.Title = req.Title.Trim();
        entity.Description = req.Description;
        entity.MinSalary = req.MinSalary;
        entity.MaxSalary = req.MaxSalary;
        entity.IsActive = req.IsActive;
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<ActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = await _db.Positions.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();
        _db.Positions.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
