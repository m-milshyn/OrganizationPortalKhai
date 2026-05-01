namespace OrganizationPortal.Api.Models;

/// <summary>Результат T-SQL / FromSqlRaw для звіту по відділах.</summary>
public class DepartmentWorkloadRow
{
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public int TotalTasks { get; set; }
    public int CompletedTasks { get; set; }
    public int InProgressTasks { get; set; }
}
