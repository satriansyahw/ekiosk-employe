namespace EKiosk.Domain.Entities;

public record Department
{
    public int Id { get; init; }
    public string DeptName { get; init; } = string.Empty;
    public string? ManagerName { get; init; }
}
