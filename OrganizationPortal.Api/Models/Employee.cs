namespace OrganizationPortal.Api.Models;

public class Employee
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public decimal Salary { get; set; }
    public DateTime HireDate { get; set; }
    public int? DepartmentId { get; set; }
    public int? PositionId { get; set; }
    public string? PhoneNumber { get; set; }
    public DateTime? LastPromotionDate { get; set; }

    public Department? Department { get; set; }
    public Position? Position { get; set; }
    public ICollection<ProjectTask> AssignedTasks { get; set; } = new List<ProjectTask>();
}
