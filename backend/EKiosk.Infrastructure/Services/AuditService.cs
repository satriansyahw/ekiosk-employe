using EKiosk.Application.Interfaces;
using EKiosk.Domain.Entities;
using EKiosk.Infrastructure.Persistence;

namespace EKiosk.Infrastructure.Services;

public class AuditService : IAuditService
{
    private readonly EKioskDbContext _context;

    public AuditService(EKioskDbContext context)
    {
        _context = context;
    }

    public async Task LogActionAsync(int? employeeId, string actionType, string details, string? kioskId = null, string? ipAddress = null)
    {
        var log = new AuditLog
        {
            EmployeeId = employeeId,
            ActionType = actionType,
            Details = details,
            KioskId = kioskId,
            IpAddress = ipAddress,
            CreatedAt = DateTime.UtcNow
        };

        _context.AuditLogs.Add(log);
        await _context.SaveChangesAsync();
    }
}
