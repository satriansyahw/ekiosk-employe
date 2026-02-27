using EKiosk.API.Controllers.Base;
using EKiosk.Application.Common;
using EKiosk.Application.UseCases.Employees;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EKiosk.Application.DTOs.Employee;

namespace EKiosk.API.Controllers.v1;

[Authorize]
public class ESSController : BaseController
{
    private readonly GetEmployeeProfileUseCase _getProfileUseCase;
    private readonly GetPayslipsUseCase _getPayslipsUseCase;

    public ESSController(
        GetEmployeeProfileUseCase getProfileUseCase,
        GetPayslipsUseCase getPayslipsUseCase)
    {
        _getProfileUseCase = getProfileUseCase;
        _getPayslipsUseCase = getPayslipsUseCase;
    }

    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile()
    {
        var employeeIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(employeeIdStr, out var employeeId)) return Unauthorized();

        var profile = await _getProfileUseCase.ExecuteAsync(employeeId);
        if (profile == null) return NotFound(new { error = "Profile not found." });

        return Ok(Result<object>.Success(profile));
    }

    [HttpGet("payslips")]
    public async Task<IActionResult> GetPayslips()
    {
        var employeeIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(employeeIdStr, out var employeeId)) return Unauthorized();

        var kioskId = Request.Headers["X-Kiosk-Id"].ToString();
        var payslips = await _getPayslipsUseCase.ExecuteAsync(employeeId, kioskId);

        return Ok(Result<object>.Success(payslips));
    }

    [HttpGet("leave-balance")]
    public async Task<IActionResult> GetLeaveBalance()
    {
        var employeeIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(employeeIdStr, out var employeeId)) return Unauthorized();

        var useCase = HttpContext.RequestServices.GetRequiredService<GetLeaveBalanceUseCase>();
        var result = await useCase.ExecuteAsync(employeeId);
        return HandleResult(result);
    }

    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request)
    {
        var employeeIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(employeeIdStr, out var employeeId)) return Unauthorized();

        var kioskId = Request.Headers["X-Kiosk-Id"].ToString();
        var useCase = HttpContext.RequestServices.GetRequiredService<UpdateProfileUseCase>();
        var result = await useCase.ExecuteAsync(employeeId, request, kioskId);
        return HandleResult(result);
    }
}
