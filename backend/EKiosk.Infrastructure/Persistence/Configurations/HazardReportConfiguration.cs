using EKiosk.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EKiosk.Infrastructure.Persistence.Configurations;

public class HazardReportConfiguration : IEntityTypeConfiguration<HazardReport>
{
    public void Configure(EntityTypeBuilder<HazardReport> builder)
    {
        builder.ToTable("hazard_reports");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.ReporterId).HasColumnName("reporter_id");
        builder.Property(x => x.Location).HasColumnName("location").HasMaxLength(255).IsRequired();
        builder.Property(x => x.Description).HasColumnName("description").IsRequired();
        builder.Property(x => x.PhotoUrl).HasColumnName("photo_url");
        builder.Property(x => x.Severity).HasColumnName("severity").HasMaxLength(20);
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(20).HasDefaultValue("Open");
        builder.Property(x => x.ReportedAt).HasColumnName("reported_at").HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.HasOne(x => x.Reporter)
            .WithMany()
            .HasForeignKey(x => x.ReporterId);
    }
}
