namespace EKiosk.Domain.Entities;

public class Department
{
    public int Id { get; set; }
    public string DeptName { get; set; } = string.Empty;
    public string? ManagerName { get; set; }
}
