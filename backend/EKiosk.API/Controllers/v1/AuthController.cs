using EKiosk.API.Controllers.Base;
using EKiosk.Application.Common;
using EKiosk.Application.DTOs.Auth;
using EKiosk.Application.UseCases.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EKiosk.API.Controllers.v1;

public class AuthController : BaseController
{
    private readonly AuthenticateUserUseCase _authenticateUseCase;

    public AuthController(AuthenticateUserUseCase authenticateUseCase)
    {
        _authenticateUseCase = authenticateUseCase;
    }

    [HttpGet("check-nik/{nik}")]
    public async Task<IActionResult> CheckNik(string nik)
    {
        var useCase = HttpContext.RequestServices.GetRequiredService<CheckNikUseCase>();
        var exists = await useCase.ExecuteAsync(nik);
        if (!exists) return NotFound(new { error = "Employee not found." });
        return Ok(Result<bool>.Success(true));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var kioskId = Request.Headers["X-Kiosk-Id"].ToString();
        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();

        var response = await _authenticateUseCase.ExecuteAsync(request, kioskId, ipAddress);
        
        if (response == null)
            return Unauthorized(new { error = "Invalid NIK or PIN, or account locked." });

        return Ok(Result<AuthResponse>.Success(response));
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        var employeeIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(employeeIdStr, out var employeeId)) return Unauthorized();

        var kioskId = Request.Headers["X-Kiosk-Id"].ToString();
        var logoutUseCase = HttpContext.RequestServices.GetRequiredService<LogoutUseCase>();
        
        await logoutUseCase.ExecuteAsync(employeeId, kioskId);
        return Ok(Result.Success());
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshRequest request)
    {
        var useCase = HttpContext.RequestServices.GetRequiredService<RefreshTokenUseCase>();
        var result = await useCase.ExecuteAsync(request);
        return HandleResult(result);
    }

    [HttpGet("debug/generate-hash/{pin}/{salt}")]
    public IActionResult GenerateHash(string pin, string salt)
    {
        var hash = BCrypt.Net.BCrypt.HashPassword(pin + salt);
        return Ok(new { pin, salt, hash });
    }
}

