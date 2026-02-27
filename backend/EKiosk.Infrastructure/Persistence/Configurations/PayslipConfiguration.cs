using EKiosk.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EKiosk.Infrastructure.Persistence.Configurations;

public class PayslipConfiguration : IEntityTypeConfiguration<Payslip>
{
    public void Configure(EntityTypeBuilder<Payslip> builder)
    {
        builder.ToTable("payslips");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.EmployeeId).HasColumnName("employee_id").IsRequired();
        builder.Property(x => x.PeriodMonth).HasColumnName("period_month").IsRequired();
        builder.Property(x => x.PeriodYear).HasColumnName("period_year").IsRequired();
        builder.Property(x => x.BasicSalary).HasColumnName("basic_salary").HasPrecision(15, 2).IsRequired();
        builder.Property(x => x.Allowances).HasColumnName("allowances").HasPrecision(15, 2).HasDefaultValue(0);
        builder.Property(x => x.Deductions).HasColumnName("deductions").HasPrecision(15, 2).HasDefaultValue(0);
        builder.Property(x => x.NetSalary).HasColumnName("net_salary").HasPrecision(15, 2).IsRequired();
        builder.Property(x => x.FilePath).HasColumnName("file_path");
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.HasOne(x => x.Employee)
            .WithMany()
            .HasForeignKey(x => x.EmployeeId);
    }
}
