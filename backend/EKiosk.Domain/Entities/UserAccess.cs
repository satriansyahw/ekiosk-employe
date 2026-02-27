namespace EKiosk.Domain.Entities;

public class UserAccess
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public string PinHash { get; set; } = string.Empty;
    public string PasswordSalt { get; set; } = string.Empty;
    public int FailedAttempts { get; set; } = 0;
    public bool IsLocked { get; set; } = false;
    public DateTime? LockUntil { get; set; }
    public DateTime? LastLoginAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation property
    public Employee? Employee { get; set; }
}
