namespace OrganizationPortal.Api.Dtos;

public record LoginRequest(string Username, string Password);

public record RegisterRequest(string Username, string Email, string Password);

public record AuthResponse(string Token);

public record UserProfileResponse(int Id, string Username, string Email, string Role, int? DepartmentId, int? EmployeeId);
