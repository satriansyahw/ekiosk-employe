namespace EKiosk.Application.DTOs.Payslip;

public record PayslipResponse(
    int Id,
    int PeriodMonth,
    int PeriodYear,
    decimal BasicSalary,
    decimal Allowances,
    decimal Deductions,
    decimal NetSalary,
    string? FilePath,
    DateTime CreatedAt
);
