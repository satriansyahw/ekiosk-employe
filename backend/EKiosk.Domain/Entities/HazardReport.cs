namespace EKiosk.Domain.Entities;

public class HazardReport
{
    public int Id { get; set; }
    public int? ReporterId { get; set; }
    public string Location { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? PhotoUrl { get; set; }
    public string? Severity { get; set; }
    public string Status { get; set; } = "Open";
    public DateTime ReportedAt { get; set; } = DateTime.UtcNow;

    // Navigation property
    public Employee? Reporter { get; set; }
}
