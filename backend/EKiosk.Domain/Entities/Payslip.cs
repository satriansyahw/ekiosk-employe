namespace EKiosk.Domain.Entities;

public record Payslip
{
    public int Id { get; init; }
    public int EmployeeId { get; init; }
    public int PeriodMonth { get; init; }
    public int PeriodYear { get; init; }
    public decimal BasicSalary { get; init; }
    public decimal Allowances { get; init; } = 0;
    public decimal Deductions { get; init; } = 0;
    public decimal NetSalary { get; init; }
    public string? FilePath { get; init; }
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;

    // Navigation property
    public Employee? Employee { get; init; }
}
