namespace EKiosk.Domain.Entities;

public record UserAccess
{
    public int Id { get; init; }
    public int EmployeeId { get; init; }
    public string PinHash { get; init; } = string.Empty;
    public string PasswordSalt { get; init; } = string.Empty;
    public int FailedAttempts { get; init; } = 0;
    public bool IsLocked { get; init; } = false;
    public DateTime? LockUntil { get; init; }
    public DateTime? LastLoginAt { get; init; }
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;

    // Navigation property
    public Employee? Employee { get; init; }
}
