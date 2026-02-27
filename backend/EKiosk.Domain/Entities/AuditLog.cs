namespace EKiosk.Domain.Entities;

public class AuditLog
{
    public int Id { get; set; }
    public string? KioskId { get; set; }
    public int? EmployeeId { get; set; }
    public string ActionType { get; set; } = string.Empty;
    public string? IpAddress { get; set; }
    public string? Details { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation property
    public Employee? Employee { get; set; }
}
