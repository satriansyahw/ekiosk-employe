using EKiosk.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EKiosk.Infrastructure.Persistence;

public class EKioskDbContext : DbContext
{
    public EKioskDbContext(DbContextOptions<EKioskDbContext> options) : base(options) { }

    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<UserAccess> UsersAccess => Set<UserAccess>();
    public DbSet<Payslip> Payslips => Set<Payslip>();
    public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();
    public DbSet<HazardReport> HazardReports => Set<HazardReport>();
    public DbSet<MealVoucher> MealVouchers => Set<MealVoucher>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(EKioskDbContext).Assembly);
    }
}
