namespace EKiosk.Domain.Entities;

public class Employee
{
    public int Id { get; set; }
    public string Nik { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public int? DepartmentId { get; set; }
    public string? Position { get; set; }
    public DateTime JoinDate { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
    
    // Navigation property
    public Department? Department { get; set; }
}
