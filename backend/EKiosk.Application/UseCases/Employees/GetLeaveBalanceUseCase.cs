using EKiosk.Application.Common;
using EKiosk.Application.Interfaces;
using EKiosk.Domain.Entities;

namespace EKiosk.Application.UseCases.Employees;

public class GetLeaveBalanceUseCase
{
    private readonly IDbService _db;

    public GetLeaveBalanceUseCase(IDbService db) => _db = db;

    public async Task<Result<DTOs.Employee.LeaveBalanceResponse>> ExecuteAsync(int employeeId)
    {
        var requests = await _db.ListAsync<LeaveRequest>(r => r.EmployeeId == employeeId);
        
        int entitled = 12; // Standard e-Kiosk policy
        int taken = requests.Count(r => r.Status == "Approved");
        int pending = requests.Count(r => r.Status == "Pending");
        int balance = entitled - taken;

        return Result<DTOs.Employee.LeaveBalanceResponse>.Success(new DTOs.Employee.LeaveBalanceResponse(
            Entitled: entitled,
            Taken: taken,
            Pending: pending,
            Balance: balance
        ));
    }
}
