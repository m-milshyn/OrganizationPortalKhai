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
public class EmployeesController : ControllerBase
{
    private readonly OrganizationDbContext _db;

    public EmployeesController(OrganizationDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<List<EmployeeResponse>>> Search(
        [FromQuery] string? q,
        [FromQuery] int? departmentId,
        CancellationToken ct)
    {
        var query = _db.Employees.AsNoTracking()
            .Include(e => e.Department)
            .Include(e => e.Position)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
        {
            var terms = q.Trim()
                .ToLower()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            foreach (var term in terms)
            {
                query = query.Where(e =>
                    e.FirstName.ToLower().Contains(term) ||
                    e.LastName.ToLower().Contains(term) ||
                    (e.FirstName + " " + e.LastName).ToLower().Contains(term) ||
                    e.Email.ToLower().Contains(term));
            }
        }

        if (departmentId.HasValue)
            query = query.Where(e => e.DepartmentId == departmentId);

        var list = await query
            .OrderBy(e => e.LastName)
            .ThenBy(e => e.FirstName)
            .Select(e => new EmployeeResponse(
                e.Id,
                e.FirstName,
                e.LastName,
                e.Email,
                e.Salary,
                e.HireDate,
                e.DepartmentId,
                e.Department != null ? e.Department.Name : null,
                e.PositionId,
                e.Position != null ? e.Position.Title : null,
                e.PhoneNumber,
                e.LastPromotionDate))
            .ToListAsync(ct);

        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EmployeeResponse>> GetById(int id, CancellationToken ct)
    {
        var e = await _db.Employees.AsNoTracking()
            .Include(x => x.Department)
            .Include(x => x.Position)
            .FirstOrDefaultAsync(x => x.Id == id, ct);
        if (e is null) return NotFound();

        return Ok(new EmployeeResponse(
            e.Id,
            e.FirstName,
            e.LastName,
            e.Email,
            e.Salary,
            e.HireDate,
            e.DepartmentId,
            e.Department?.Name,
            e.PositionId,
            e.Position?.Title,
            e.PhoneNumber,
            e.LastPromotionDate));
    }

    [HttpPost]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<ActionResult<EmployeeResponse>> Create([FromBody] CreateEmployeeRequest req, CancellationToken ct)
    {
        if (await _db.Employees.AnyAsync(e => e.Email.ToLower() == req.Email.ToLower(), ct))
            return BadRequest("Співробітник з таким email вже існує");

        var nextId = (await _db.Employees.MaxAsync(e => (int?)e.Id, ct) ?? 0) + 1;

        var entity = new Employee
        {
            Id = nextId,
            FirstName = req.FirstName.Trim(),
            LastName = req.LastName.Trim(),
            Email = req.Email.Trim(),
            Salary = req.Salary,
            HireDate = req.HireDate,
            DepartmentId = req.DepartmentId,
            PositionId = req.PositionId,
            PhoneNumber = req.PhoneNumber,
        };
        _db.Employees.Add(entity);
        await _db.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id = entity.Id },
            await LoadResponse(entity.Id, ct) ?? new EmployeeResponse(entity.Id, entity.FirstName, entity.LastName, entity.Email, entity.Salary, entity.HireDate, entity.DepartmentId, null, entity.PositionId, null, entity.PhoneNumber, entity.LastPromotionDate));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<ActionResult> Update(int id, [FromBody] UpdateEmployeeRequest req, CancellationToken ct)
    {
        var entity = await _db.Employees.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();

        if (await _db.Employees.AnyAsync(e => e.Id != id && e.Email.ToLower() == req.Email.ToLower(), ct))
            return BadRequest("Email вже зайнятий");

        entity.FirstName = req.FirstName.Trim();
        entity.LastName = req.LastName.Trim();
        entity.Email = req.Email.Trim();
        entity.Salary = req.Salary;
        entity.HireDate = req.HireDate;
        entity.DepartmentId = req.DepartmentId;
        entity.PositionId = req.PositionId;
        entity.PhoneNumber = req.PhoneNumber;

        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<ActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = await _db.Employees.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null) return NotFound();
        _db.Employees.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    private async Task<EmployeeResponse?> LoadResponse(int id, CancellationToken ct)
    {
        var e = await _db.Employees.AsNoTracking()
            .Include(x => x.Department)
            .Include(x => x.Position)
            .FirstOrDefaultAsync(x => x.Id == id, ct);
        if (e is null) return null;
        return new EmployeeResponse(
            e.Id,
            e.FirstName,
            e.LastName,
            e.Email,
            e.Salary,
            e.HireDate,
            e.DepartmentId,
            e.Department?.Name,
            e.PositionId,
            e.Position?.Title,
            e.PhoneNumber,
            e.LastPromotionDate);
    }
}
