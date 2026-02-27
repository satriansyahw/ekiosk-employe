using EKiosk.Application.Common;
using EKiosk.Application.DTOs.Operations;
using EKiosk.Application.Interfaces;

namespace EKiosk.Application.UseCases.Operations;

public class SubmitSuggestionUseCase
{
    private readonly IAuditService _audit;

    public SubmitSuggestionUseCase(IAuditService audit) => _audit = audit;

    public async Task<Result> ExecuteAsync(int? employeeId, SuggestionRequest request, string? kioskId = null)
    {
        var id = request.IsAnonymous ? null : employeeId;
        await _audit.LogActionAsync(id, "SUGGESTION_SUBMITTED", $"Title: {request.Title} | Content: {request.Content}", kioskId);
        return Result.Success();
    }
}
