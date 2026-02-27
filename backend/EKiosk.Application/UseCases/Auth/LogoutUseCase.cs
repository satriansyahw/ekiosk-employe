using EKiosk.Application.Common;
using EKiosk.Application.Interfaces;
using EKiosk.Domain.Entities;

namespace EKiosk.Application.UseCases.Auth;

public class LogoutUseCase
{
    private readonly IAuditService _audit;

    public LogoutUseCase(IAuditService audit) => _audit = audit;

    public async Task<Result> ExecuteAsync(int employeeId, string? kioskId = null)
    {
        await _audit.LogActionAsync(employeeId, "LOGOUT", "User logged out from kiosk", kioskId);
        return Result.Success();
    }
}
