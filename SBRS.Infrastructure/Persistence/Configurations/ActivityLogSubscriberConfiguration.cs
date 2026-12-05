using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SBRS.Domain.Entities;

namespace SBRS.Infrastructure.Persistence.Configurations;

public class ActivityLogSubscriberConfiguration
    : IEntityTypeConfiguration<ActivityLogSubscriberEntity>
{
    public void Configure(EntityTypeBuilder<ActivityLogSubscriberEntity> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.BeneficiaryId).IsRequired();
        builder.Property(x => x.ActivityLogId).IsRequired();
        builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(x => x.CreatedAt).IsRequired();

        builder.HasOne(x => x.Beneficiary).WithMany()
            .HasForeignKey(x => x.BeneficiaryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ActivityLog).WithMany()
            .HasForeignKey(x => x.ActivityLogId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.BeneficiaryId, x.ActivityLogId })
            .IsUnique()
            .HasFilter("is_active = true");
    }
}
