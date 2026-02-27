namespace EKiosk.Domain.Entities;

public record LeaveRequest
{
    public int Id { get; init; }
    public int EmployeeId { get; init; }
    public string? LeaveType { get; init; }
    public DateTime StartDate { get; init; }
    public DateTime EndDate { get; init; }
    public string? Reason { get; init; }
    public string Status { get; init; } = "Pending";
    public int? ApprovedBy { get; init; }
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;

    // Navigation properties
    public Employee? Employee { get; init; }
    public Employee? Approver { get; init; }
}
