using EKiosk.Application.DTOs.Hazard;
using EKiosk.Application.Interfaces;
using EKiosk.Domain.Entities;

namespace EKiosk.Application.UseCases.HSE;

public class SubmitHazardReportUseCase
{
    private readonly IDbService _db;
    private readonly IAuditService _audit;

    public SubmitHazardReportUseCase(IDbService db, IAuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    public async Task<HazardReportResponse> ExecuteAsync(int reporterId, ReportHazardRequest request, string? kioskId = null)
    {
        var report = new HazardReport
        {
            ReporterId = reporterId,
            Location = request.Location,
            Description = request.Description,
            PhotoUrl = request.PhotoUrl,
            Severity = request.Severity,
            Status = "Open",
            ReportedAt = DateTime.UtcNow
        };

        await _db.AddAsync(report);
        await _db.SaveChangesAsync();

        await _audit.LogActionAsync(reporterId, "HAZARD_REPORTED", $"Report ID: {report.Id}", kioskId);

        return new HazardReportResponse(
            Id: report.Id,
            Location: report.Location,
            Description: report.Description,
            PhotoUrl: report.PhotoUrl,
            Severity: report.Severity,
            Status: report.Status,
            ReportedAt: report.ReportedAt
        );
    }
}
