using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SBRS.Domain.Entities;

namespace SBRS.Infrastructure.Persistence.Configurations;

public class ActivityLogSessionConfiguration : IEntityTypeConfiguration<ActivityLogSessionEntity>
{
    public void Configure(EntityTypeBuilder<ActivityLogSessionEntity> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.ActivityLogId).IsRequired();
        builder.Property(x => x.Date).IsRequired();
        builder.Property(x => x.IsCompleted).IsRequired();
        builder.Property(x => x.Note).HasColumnType("text");
        builder.Property(x => x.IsActive).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();

        builder.HasOne(x => x.ActivityLog).WithMany()
            .HasForeignKey(x => x.ActivityLogId)
            .OnDelete(DeleteBehavior.Restrict);

        // one active session per log per date; a soft-deleted session frees the date again
        builder.HasIndex(x => new { x.ActivityLogId, x.Date })
            .IsUnique()
            .HasFilter("is_active = true");
    }
}
