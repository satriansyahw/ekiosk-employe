using EKiosk.Application.Common;
using EKiosk.Application.DTOs.HSE;
using EKiosk.Application.Interfaces;

namespace EKiosk.Application.UseCases.HSE;

public class SubmitSafetyBriefingUseCase
{
    private readonly IAuditService _audit;

    public SubmitSafetyBriefingUseCase(IAuditService audit) => _audit = audit;

    public async Task<Result> ExecuteAsync(int employeeId, SafetyBriefingRequest request, string? kioskId = null)
    {
        await _audit.LogActionAsync(employeeId, "SAFETY_BRIEFING_COMPLETED", $"Briefing: {request.Title} ({request.BriefingId})", kioskId);
        return Result.Success();
    }
}
