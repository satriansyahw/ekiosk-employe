namespace EKiosk.Domain.Entities;

public class Payslip
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public int PeriodMonth { get; set; }
    public int PeriodYear { get; set; }
    public decimal BasicSalary { get; set; }
    public decimal Allowances { get; set; } = 0;
    public decimal Deductions { get; set; } = 0;
    public decimal NetSalary { get; set; }
    public string? FilePath { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation property
    public Employee? Employee { get; set; }
}
