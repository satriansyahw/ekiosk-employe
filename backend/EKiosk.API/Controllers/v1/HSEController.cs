using EKiosk.API.Controllers.Base;
using EKiosk.Application.Common;
using EKiosk.Application.DTOs.Hazard;
using EKiosk.Application.UseCases.HSE;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EKiosk.Application.DTOs.HSE;

namespace EKiosk.API.Controllers.v1;

[Authorize]
public class HSEController : BaseController
{
    private readonly SubmitHazardReportUseCase _submitReportUseCase;

    public HSEController(SubmitHazardReportUseCase submitReportUseCase)
    {
        _submitReportUseCase = submitReportUseCase;
    }

    [HttpPost("hazard-report")]
    public async Task<IActionResult> SubmitHazardReport([FromBody] ReportHazardRequest request)
    {
        var employeeIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(employeeIdStr, out var employeeId)) return Unauthorized();

        var kioskId = Request.Headers["X-Kiosk-Id"].ToString();
        var response = await _submitReportUseCase.ExecuteAsync(employeeId, request, kioskId);

        return Ok(Result<HazardReportResponse>.Success(response));
    }

    [HttpPost("safety-briefing")]
    public async Task<IActionResult> SubmitSafetyBriefing([FromBody] SafetyBriefingRequest request)
    {
        var employeeIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(employeeIdStr, out var employeeId)) return Unauthorized();

        var kioskId = Request.Headers["X-Kiosk-Id"].ToString();
        var useCase = HttpContext.RequestServices.GetRequiredService<SubmitSafetyBriefingUseCase>();
        var result = await useCase.ExecuteAsync(employeeId, request, kioskId);
        return HandleResult(result);
    }
}
