using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SBRS.Domain.Entities;

namespace SBRS.Infrastructure.Persistence.Configurations;

public class ActivityLogAttendanceConfiguration : IEntityTypeConfiguration<ActivityLogAttendanceEntity>
{
    public void Configure(EntityTypeBuilder<ActivityLogAttendanceEntity> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.ActivityLogSessionId).IsRequired();
        builder.Property(x => x.ActivityLogSubscriberId).IsRequired();
        builder.Property(x => x.IsAttended).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();

        builder.HasOne(x => x.ActivityLogSession).WithMany()
            .HasForeignKey(x => x.ActivityLogSessionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ActivityLogSubscriber).WithMany()
            .HasForeignKey(x => x.ActivityLogSubscriberId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.ActivityLogSessionId, x.ActivityLogSubscriberId })
            .IsUnique();
    }
}
