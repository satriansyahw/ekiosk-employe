using EKiosk.Application.Common;
using EKiosk.Application.DTOs.Auth;
using EKiosk.Application.Interfaces;
using EKiosk.Domain.Entities;
using System.Security.Claims;

namespace EKiosk.Application.UseCases.Auth;

public class RefreshTokenUseCase
{
    private readonly IIdentityService _identity;
    private readonly IDbService _db;

    public RefreshTokenUseCase(IIdentityService identity, IDbService db)
    {
        _identity = identity;
        _db = db;
    }

    public async Task<Result<AuthResponse>> ExecuteAsync(RefreshRequest request)
    {
        var principal = _identity.GetPrincipalFromToken(request.Token);
        if (principal == null) return Result<AuthResponse>.Failure("Invalid token claims");

        var employeeIdStr = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(employeeIdStr, out var employeeId)) return Result<AuthResponse>.Failure("Invalid employee identification");

        var employee = await _db.GetAsync<Employee>(e => e.Id == employeeId && e.IsActive);
        if (employee == null) return Result<AuthResponse>.Failure("Employee not found or inactive");

        var newToken = _identity.GenerateToken(employee);
        
        return Result<AuthResponse>.Success(new AuthResponse(
            Token: newToken,
            EmployeeId: employee.Id,
            Nik: employee.Nik,
            FullName: employee.FullName,
            Position: employee.Position,
            DepartmentName: employee.Department?.DeptName
        ));
    }
}
