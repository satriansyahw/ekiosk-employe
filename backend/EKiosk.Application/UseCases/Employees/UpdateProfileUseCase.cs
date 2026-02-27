using EKiosk.Application.Common;
using EKiosk.Application.DTOs.Employee;
using EKiosk.Application.Interfaces;
using EKiosk.Domain.Entities;

namespace EKiosk.Application.UseCases.Employees;

public class UpdateProfileUseCase
{
    private readonly IDbService _db;
    private readonly IAuditService _audit;

    public UpdateProfileUseCase(IDbService db, IAuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    public async Task<Result> ExecuteAsync(int employeeId, UpdateProfileRequest request, string? kioskId = null)
    {
        var employee = await _db.GetAsync<Employee>(e => e.Id == employeeId);
        if (employee == null) return Result.Failure("Employee not found");

        var updatedEmployee = employee with 
        { 
            Email = request.Email ?? employee.Email,
            PhoneNumber = request.PhoneNumber ?? employee.PhoneNumber
        };

        await _db.UpdateAsync(updatedEmployee);
        await _db.SaveChangesAsync();

        await _audit.LogActionAsync(employeeId, "PROFILE_UPDATED", $"Email: {request.Email}, Phone: {request.PhoneNumber}", kioskId);

        return Result.Success();
    }
}
