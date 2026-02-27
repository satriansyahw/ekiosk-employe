using EKiosk.Application.Interfaces;
using EKiosk.Domain.Entities;

namespace EKiosk.Application.UseCases.Auth;

public class CheckNikUseCase
{
    private readonly IDbService _db;

    public CheckNikUseCase(IDbService db)
    {
        _db = db;
    }

    public async Task<bool> ExecuteAsync(string nik)
    {
        if (string.IsNullOrWhiteSpace(nik)) return false;
        
        var employee = await _db.GetAsync<Employee>(e => e.Nik == nik && e.IsActive);
        return employee != null;
    }
}
