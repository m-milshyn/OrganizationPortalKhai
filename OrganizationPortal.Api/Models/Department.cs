namespace OrganizationPortal.Api.Models;

public class Department
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Budget { get; set; }
    public DateTime CreatedDate { get; set; }
    public bool IsActive { get; set; }
    public string? Description { get; set; }
    public string? Location { get; set; }
    public DateTime? LastModifiedDate { get; set; }

    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    public ICollection<Project> Projects { get; set; } = new List<Project>();
}
