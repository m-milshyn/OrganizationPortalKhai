namespace OrganizationPortal.Api.Models;

/// <summary>Задача проєкту (таблиця Tasks).</summary>
public class ProjectTask
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Priority { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? CompletedDate { get; set; }
    public int ProjectId { get; set; }
    public int? AssignedEmployeeId { get; set; }

    public Project Project { get; set; } = null!;
    public Employee? AssignedEmployee { get; set; }
}
