using EKiosk.Application.Interfaces;
using EKiosk.Domain.Entities;

namespace EKiosk.Application.UseCases.Operations;

public class ClaimMealVoucherUseCase
{
    private readonly IDbService _db;
    private readonly IAuditService _audit;

    public ClaimMealVoucherUseCase(IDbService db, IAuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    public async Task<bool> ExecuteAsync(int employeeId, string? kioskId = null)
    {
        // Check if already claimed today
        var today = DateTime.UtcNow.Date;
        var existing = await _db.GetAsync<MealVoucher>(v => v.EmployeeId == employeeId && v.IssueDate == today);
        
        if (existing != null) return false;

        var voucher = new MealVoucher
        {
            EmployeeId = employeeId,
            IssueDate = today,
            IsRedeemed = false
        };

        await _db.AddAsync(voucher);
        await _db.SaveChangesAsync();

        await _audit.LogActionAsync(employeeId, "MEAL_VOUCHER_CLAIMED", $"Voucher ID: {voucher.Id}", kioskId);

        return true;
    }
}
