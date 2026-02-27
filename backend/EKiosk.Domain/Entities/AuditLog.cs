namespace EKiosk.Domain.Entities;

public record AuditLog
{
    public int Id { get; init; }
    public string? KioskId { get; init; }
    public int? EmployeeId { get; init; }
    public string? ActionType { get; init; }
    public string? IpAddress { get; init; }
    public string? Details { get; init; }
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;

    // Navigation property
    public Employee? Employee { get; init; }
}
