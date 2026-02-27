using EKiosk.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EKiosk.Infrastructure.Persistence.Configurations;

public class MealVoucherConfiguration : IEntityTypeConfiguration<MealVoucher>
{
    public void Configure(EntityTypeBuilder<MealVoucher> builder)
    {
        builder.ToTable("meal_vouchers");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.EmployeeId).HasColumnName("employee_id").IsRequired();
        builder.Property(x => x.IssueDate).HasColumnName("issue_date").HasDefaultValueSql("CURRENT_DATE");
        builder.Property(x => x.IsRedeemed).HasColumnName("is_redeemed").HasDefaultValue(false);
        builder.Property(x => x.RedeemedAt).HasColumnName("redeemed_at");

        builder.HasOne(x => x.Employee)
            .WithMany()
            .HasForeignKey(x => x.EmployeeId);
    }
}
