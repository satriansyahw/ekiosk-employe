namespace EKiosk.Application.DTOs.Hazard;

public record ReportHazardRequest(
    string Location,
    string Description,
    string? PhotoUrl,
    string? Severity
);

public record HazardReportResponse(
    int Id,
    string Location,
    string Description,
    string? PhotoUrl,
    string? Severity,
    string Status,
    DateTime ReportedAt
);
