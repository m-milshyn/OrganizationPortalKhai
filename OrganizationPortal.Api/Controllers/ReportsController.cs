using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using OrganizationPortal.Api.Data;
using OrganizationPortal.Api.Models;
using OrganizationPortal.Api.Services;

namespace OrganizationPortal.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = $"{UserRoles.Admin},{UserRoles.Manager}")]
public class ReportsController : ControllerBase
{
    private readonly OrganizationDbContext _db;
    private readonly ICurrentUserService _currentUser;

    public ReportsController(OrganizationDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    /// <summary>
    /// Звіт: навантаження по відділах (кількість задач за статусами). Демонстрація FromSqlRaw + T-SQL.
    /// </summary>
    [HttpGet("department-workload")]
    public async Task<ActionResult<List<DepartmentWorkloadRow>>> DepartmentWorkload(
        [FromQuery] int? departmentId,
        CancellationToken ct)
    {
        var user = await _currentUser.GetCurrentUserAsync(ct);
        if (user is null) return Unauthorized();

        var param = new SqlParameter("@deptId", (object?)departmentId ?? DBNull.Value);

        var sql = @"
SELECT
    d.Id AS DepartmentId,
    d.Name AS DepartmentName,
    COUNT(t.Id) AS TotalTasks,
    COALESCE(SUM(CASE WHEN t.Status = N'Завершено' THEN 1 ELSE 0 END), 0) AS CompletedTasks,
    COALESCE(SUM(CASE WHEN t.Status = N'В процесі' THEN 1 ELSE 0 END), 0) AS InProgressTasks
FROM Departments d
LEFT JOIN Employees e ON e.DepartmentId = d.Id
LEFT JOIN Tasks t ON t.AssignedEmployeeId = e.Id
WHERE (@deptId IS NULL OR d.Id = @deptId)
GROUP BY d.Id, d.Name
ORDER BY d.Name;
";

        var rows = await _db.DepartmentWorkloadRows
            .FromSqlRaw(sql, param)
            .ToListAsync(ct);

        return Ok(rows);
    }
}
