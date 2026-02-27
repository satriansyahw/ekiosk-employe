using EKiosk.Application.DTOs.Employee;
using EKiosk.Application.Interfaces;
using EKiosk.Domain.Entities;

namespace EKiosk.Application.UseCases.Employees;

public class GetEmployeeProfileUseCase
{
    private readonly IDbService _db;

    public GetEmployeeProfileUseCase(IDbService db) => _db = db;

    public async Task<EmployeeResponse?> ExecuteAsync(int employeeId)
    {
        var employee = await _db.GetAsync<Employee>(e => e.Id == employeeId && e.IsActive);
        if (employee == null) return null;

        return new EmployeeResponse(
            Id: employee.Id,
            Nik: employee.Nik,
            FullName: employee.FullName,
            Email: employee.Email,
            PhoneNumber: employee.PhoneNumber,
            Position: employee.Position,
            DepartmentName: employee.Department?.DeptName,
            JoinDate: employee.JoinDate,
            IsActive: employee.IsActive
        );
    }
}
