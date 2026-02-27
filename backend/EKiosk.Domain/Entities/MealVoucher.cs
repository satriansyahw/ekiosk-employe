namespace EKiosk.Domain.Entities;

public class MealVoucher
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public DateTime IssueDate { get; set; } = DateTime.UtcNow.Date;
    public bool IsRedeemed { get; set; } = false;
    public DateTime? RedeemedAt { get; set; }

    // Navigation property
    public Employee? Employee { get; set; }
}
