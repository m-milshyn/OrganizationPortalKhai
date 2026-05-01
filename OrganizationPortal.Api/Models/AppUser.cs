namespace OrganizationPortal.Api.Models;

/// <summary>
/// Обліковий запис користувача системи (окремо від співробітника HR).
/// </summary>
public class AppUser
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>Admin, Manager, Employee</summary>
    public string Role { get; set; } = string.Empty;

    /// <summary>Відділ для менеджера (обмеження доступу).</summary>
    public int? DepartmentId { get; set; }

    /// <summary>Зв'язок із карткою співробітника для ролі Employee.</summary>
    public int? EmployeeId { get; set; }

    public Department? Department { get; set; }
    public Employee? Employee { get; set; }
}
