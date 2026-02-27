namespace EKiosk.Domain.Entities;

public record MealVoucher
{
    public int Id { get; init; }
    public int EmployeeId { get; init; }
    public DateTime IssueDate { get; init; } = DateTime.UtcNow;
    public bool IsRedeemed { get; init; } = false;
    public DateTime? RedeemedAt { get; init; }

    // Navigation property
    public Employee? Employee { get; init; }
}
