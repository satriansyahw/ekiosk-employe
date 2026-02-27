using EKiosk.Application.DTOs.Auth;
using EKiosk.Application.Interfaces;
using EKiosk.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EKiosk.Application.UseCases.Auth;

public class AuthenticateUserUseCase
{
    private readonly IDbService _db;
    private readonly IIdentityService _identity;
    private readonly IAuditService _audit;
    private readonly ILogger<AuthenticateUserUseCase> _logger;

    public AuthenticateUserUseCase(
        IDbService db, 
        IIdentityService identity, 
        IAuditService audit,
        ILogger<AuthenticateUserUseCase> logger)
    {
        _db = db;
        _identity = identity;
        _audit = audit;
        _logger = logger;
    }

    public async Task<AuthResponse?> ExecuteAsync(LoginRequest request, string? kioskId = null, string? ipAddress = null)
    {
        var employee = await _db.GetAsync<Employee>(e => e.Nik == request.Nik && e.IsActive);
        if (employee == null)
        {
            await _audit.LogActionAsync(null, "LOGIN_FAILED", $"Invalid NIK: {request.Nik}", kioskId, ipAddress);
            return null;
        }

        var access = await _db.GetAsync<UserAccess>(a => a.EmployeeId == employee.Id);
        if (access == null) return null;

        // Check Lockout
        if (access.IsLocked && access.LockUntil > DateTime.UtcNow)
        {
            await _audit.LogActionAsync(employee.Id, "LOGIN_LOCKED", "Account is currently locked", kioskId, ipAddress);
            return null;
        }

        // Verify PIN
        if (!_identity.VerifyPin(request.Pin, access.PasswordSalt, access.PinHash))
        {
            await HandleFailedAttempt(access, employee.Id, kioskId, ipAddress);
            return null;
        }

        // Success - Reset counters
        await HandleSuccessfulLogin(access, employee.Id, kioskId, ipAddress);

        var token = _identity.GenerateToken(employee);
        
        return new AuthResponse(
            Token: token,
            EmployeeId: employee.Id,
            Nik: employee.Nik,
            FullName: employee.FullName,
            Position: employee.Position,
            DepartmentName: employee.Department?.DeptName
        );
    }

    private async Task HandleFailedAttempt(UserAccess access, int employeeId, string? kioskId, string? ipAddress)
    {
        access.FailedAttempts++;
        bool shouldLock = access.FailedAttempts >= 3;
        access.IsLocked = shouldLock;
        
        if (shouldLock)
        {
            access.LockUntil = DateTime.UtcNow.AddMinutes(15);
        }

        await _db.SaveChangesAsync();

        await _audit.LogActionAsync(employeeId, "LOGIN_FAILED", $"Failed attempt {access.FailedAttempts}. LockApplied: {shouldLock}", kioskId, ipAddress);
    }

    private async Task HandleSuccessfulLogin(UserAccess access, int employeeId, string? kioskId, string? ipAddress)
    {
        access.FailedAttempts = 0;
        access.IsLocked = false;
        access.LockUntil = null;
        access.LastLoginAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        await _audit.LogActionAsync(employeeId, "LOGIN_SUCCESS", "Authentication successful", kioskId, ipAddress);
    }
}
