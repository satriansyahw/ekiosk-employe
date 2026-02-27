namespace EKiosk.Domain.Entities;

public record Employee
{
    public int Id { get; init; }
    public string Nik { get; init; } = string.Empty;
    public string FullName { get; init; } = string.Empty;
    public string? Email { get; init; }
    public string? PhoneNumber { get; init; }
    public int? DepartmentId { get; init; }
    public string? Position { get; init; }
    public DateTime JoinDate { get; init; } = DateTime.UtcNow;
    public bool IsActive { get; init; } = true;
    
    // Navigation property
    public Department? Department { get; init; }
}
