using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SBRS.Domain.Entities;

namespace SBRS.Infrastructure.Persistence.Configurations;

public class ActivityLogStaffAttendanceConfiguration
    : IEntityTypeConfiguration<ActivityLogStaffAttendanceEntity>
{
    public void Configure(EntityTypeBuilder<ActivityLogStaffAttendanceEntity> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.ActivityLogSessionId).IsRequired();
        builder.Property(x => x.ActivityLogStaffId).IsRequired();
        builder.Property(x => x.IsAttended).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();

        builder.HasOne(x => x.ActivityLogSession).WithMany()
            .HasForeignKey(x => x.ActivityLogSessionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ActivityLogStaff).WithMany()
            .HasForeignKey(x => x.ActivityLogStaffId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.ActivityLogSessionId, x.ActivityLogStaffId })
            .IsUnique();
    }
}
