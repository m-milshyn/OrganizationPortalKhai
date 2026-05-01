namespace OrganizationPortal.Api.Dtos;

public record PositionResponse(
    int Id,
    string Title,
    string? Description,
    decimal MinSalary,
    decimal MaxSalary,
    DateTime CreatedDate,
    bool IsActive);

public record CreatePositionRequest(string Title, string? Description, decimal MinSalary, decimal MaxSalary, bool IsActive);

public record UpdatePositionRequest(string Title, string? Description, decimal MinSalary, decimal MaxSalary, bool IsActive);
