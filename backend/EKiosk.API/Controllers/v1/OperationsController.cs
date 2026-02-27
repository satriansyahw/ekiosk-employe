using EKiosk.API.Controllers.Base;
using EKiosk.Application.Common;
using EKiosk.Application.UseCases.Operations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EKiosk.Application.DTOs.Operations;

namespace EKiosk.API.Controllers.v1;

[Authorize]
public class OperationsController : BaseController
{
    private readonly ClaimMealVoucherUseCase _claimVoucherUseCase;

    public OperationsController(ClaimMealVoucherUseCase claimVoucherUseCase)
    {
        _claimVoucherUseCase = claimVoucherUseCase;
    }

    [HttpPost("meal-voucher/claim")]
    public async Task<IActionResult> ClaimVoucher()
    {
        var employeeIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(employeeIdStr, out var employeeId)) return Unauthorized();

        var kioskId = Request.Headers["X-Kiosk-Id"].ToString();
        var success = await _claimVoucherUseCase.ExecuteAsync(employeeId, kioskId);

        if (!success)
            return BadRequest(new { error = "Voucher already claimed for today." });

        return Ok(Result.Success());
    }

    [HttpPost("suggestions")]
    public async Task<IActionResult> SubmitSuggestion([FromBody] SuggestionRequest request)
    {
        int? employeeId = null;
        if (!request.IsAnonymous)
        {
            var employeeIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(employeeIdStr, out var id)) employeeId = id;
        }

        var kioskId = Request.Headers["X-Kiosk-Id"].ToString();
        var useCase = HttpContext.RequestServices.GetRequiredService<SubmitSuggestionUseCase>();
        var result = await useCase.ExecuteAsync(employeeId, request, kioskId);
        return HandleResult(result);
    }
}
