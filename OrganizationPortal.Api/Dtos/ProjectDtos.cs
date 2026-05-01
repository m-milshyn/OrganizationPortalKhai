namespace OrganizationPortal.Api.Dtos;

public record ProjectResponse(
    int Id,
    string Name,
    string? Description,
    decimal Budget,
    DateTime StartDate,
    DateTime? EndDate,
    string Status,
    int? DepartmentId,
    string? DepartmentName,
    DateTime CreatedDate);

public record CreateProjectRequest(
    string Name,
    string? Description,
    decimal Budget,
    DateTime StartDate,
    DateTime? EndDate,
    string Status,
    int? DepartmentId);

public record UpdateProjectRequest(
    string Name,
    string? Description,
    decimal Budget,
    DateTime StartDate,
    DateTime? EndDate,
    string Status,
    int? DepartmentId);
