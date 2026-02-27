namespace EKiosk.Application.DTOs.Employee;

public record EmployeeResponse(
    int Id,
    string Nik,
    string FullName,
    string? Email,
    string? PhoneNumber,
    string? Position,
    string? DepartmentName,
    DateTime JoinDate,
    bool IsActive
);
