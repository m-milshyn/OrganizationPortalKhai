namespace OrganizationPortal.Api.Dtos;

public record ProjectTaskResponse(
    int Id,
    string Title,
    string? Description,
    string Priority,
    string Status,
    DateTime CreatedDate,
    DateTime? StartDate,
    DateTime? DueDate,
    DateTime? CompletedDate,
    int ProjectId,
    string ProjectName,
    int? AssignedEmployeeId,
    string? AssignedEmployeeName);

public record CreateProjectTaskRequest(
    string Title,
    string? Description,
    string Priority,
    string Status,
    DateTime? StartDate,
    DateTime? DueDate,
    int ProjectId,
    int? AssignedEmployeeId);

public record UpdateProjectTaskRequest(
    string Title,
    string? Description,
    string Priority,
    string Status,
    DateTime? StartDate,
    DateTime? DueDate,
    DateTime? CompletedDate,
    int ProjectId,
    int? AssignedEmployeeId);

public record UpdateTaskStatusRequest(string Status);
