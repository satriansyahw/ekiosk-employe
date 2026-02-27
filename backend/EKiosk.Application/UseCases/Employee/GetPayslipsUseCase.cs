using EKiosk.Application.DTOs.Payslip;
using EKiosk.Application.Interfaces;
using EKiosk.Domain.Entities;

namespace EKiosk.Application.UseCases.Employees;

public class GetPayslipsUseCase
{
    private readonly IDbService _db;
    private readonly IAuditService _audit;

    public GetPayslipsUseCase(IDbService db, IAuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    public async Task<List<PayslipResponse>> ExecuteAsync(int employeeId, string? kioskId = null)
    {
        var payslips = await _db.ListAsync<Payslip>(p => p.EmployeeId == employeeId);
        
        await _audit.LogActionAsync(employeeId, "PAYSLIP_VIEW_LIST", $"Viewed list of {payslips.Count} payslips", kioskId);

        return payslips.Select(p => new PayslipResponse(
            Id: p.Id,
            PeriodMonth: p.PeriodMonth,
            PeriodYear: p.PeriodYear,
            BasicSalary: p.BasicSalary,
            Allowances: p.Allowances,
            Deductions: p.Deductions,
            NetSalary: p.NetSalary,
            FilePath: p.FilePath,
            CreatedAt: p.CreatedAt
        )).ToList();
    }
}
