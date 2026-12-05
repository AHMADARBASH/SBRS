using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SBRS.Domain.Entities;

namespace SBRS.Infrastructure.Persistence.Configurations;

public class ActivityLogStaffConfiguration : IEntityTypeConfiguration<ActivityLogStaffEntity>
{
    public void Configure(EntityTypeBuilder<ActivityLogStaffEntity> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.ActivityLogId).IsRequired();
        builder.Property(x => x.StaffId).IsRequired();
        builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(x => x.CreatedAt).IsRequired();

        builder.HasOne(x => x.Staff).WithMany()
            .HasForeignKey(x => x.StaffId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ActivityLog).WithMany()
            .HasForeignKey(x => x.ActivityLogId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.ActivityLogId, x.StaffId })
            .IsUnique()
            .HasFilter("is_active = true");
    }
}
