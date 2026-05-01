namespace OrganizationPortal.Api.Dtos;

public record DepartmentResponse(
    int Id,
    string Name,
    decimal Budget,
    DateTime CreatedDate,
    bool IsActive,
    string? Description,
    string? Location,
    DateTime? LastModifiedDate);

public record CreateDepartmentRequest(
    string Name,
    decimal Budget,
    bool IsActive,
    string? Description,
    string? Location);

public record UpdateDepartmentRequest(
    string Name,
    decimal Budget,
    bool IsActive,
    string? Description,
    string? Location);
