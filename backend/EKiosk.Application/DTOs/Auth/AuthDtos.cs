namespace EKiosk.Application.DTOs.Auth;

public record LoginRequest(string Nik, string Pin);

public record AuthResponse(
    string Token,
    int EmployeeId,
    string Nik,
    string FullName,
    string? Position,
    string? DepartmentName
);
