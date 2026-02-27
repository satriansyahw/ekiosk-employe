namespace EKiosk.Application.DTOs.Leave;

public record CreateLeaveRequest(
    string LeaveType,
    DateTime StartDate,
    DateTime EndDate,
    string Reason
);

public record LeaveRequestResponse(
    int Id,
    string LeaveType,
    DateTime StartDate,
    DateTime EndDate,
    string Reason,
    string Status,
    string? ApprovedByFullName,
    DateTime CreatedAt
);
