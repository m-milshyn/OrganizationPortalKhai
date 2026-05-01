namespace OrganizationPortal.Api.Dtos;

public record EmployeeResponse(
    int Id,
    string FirstName,
    string LastName,
    string Email,
    decimal Salary,
    DateTime HireDate,
    int? DepartmentId,
    string? DepartmentName,
    int? PositionId,
    string? PositionTitle,
    string? PhoneNumber,
    DateTime? LastPromotionDate);

public record CreateEmployeeRequest(
    string FirstName,
    string LastName,
    string Email,
    decimal Salary,
    DateTime HireDate,
    int? DepartmentId,
    int? PositionId,
    string? PhoneNumber);

public record UpdateEmployeeRequest(
    string FirstName,
    string LastName,
    string Email,
    decimal Salary,
    DateTime HireDate,
    int? DepartmentId,
    int? PositionId,
    string? PhoneNumber);
