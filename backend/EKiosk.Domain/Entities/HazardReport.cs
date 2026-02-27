namespace EKiosk.Domain.Entities;

public record HazardReport
{
    public int Id { get; init; }
    public int? ReporterId { get; init; }
    public string Location { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string? PhotoUrl { get; init; }
    public string? Severity { get; init; }
    public string Status { get; init; } = "Open";
    public DateTime ReportedAt { get; init; } = DateTime.UtcNow;

    // Navigation property
    public Employee? Reporter { get; init; }
}
