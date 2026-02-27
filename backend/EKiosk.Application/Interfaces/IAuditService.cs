namespace EKiosk.Application.Interfaces;

public interface IAuditService
{
    Task LogActionAsync(int? employeeId, string actionType, string details, string? kioskId = null, string? ipAddress = null);
}
