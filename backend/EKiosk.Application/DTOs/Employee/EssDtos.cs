namespace EKiosk.Application.DTOs.Employee;

public record UpdateProfileRequest(string? Email, string? PhoneNumber);

public record LeaveBalanceResponse(
    int Entitled,
    int Taken,
    int Pending,
    int Balance
);
