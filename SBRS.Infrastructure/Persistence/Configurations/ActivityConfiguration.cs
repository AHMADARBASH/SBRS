using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SBRS.Domain.Entities;

namespace SBRS.Infrastructure.Persistence.Configurations;

public class ActivityConfiguration : IEntityTypeConfiguration<ActivityEntity>
{
    public void Configure(EntityTypeBuilder<ActivityEntity> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.ArName).IsRequired().HasMaxLength(200);
        builder.Property(x => x.EnName).IsRequired().HasMaxLength(200);
        builder.Property(x => x.IsActive).IsRequired();
        builder.Property(x => x.IsDeleted).IsRequired();
        builder.Property(x => x.Details).HasMaxLength(4000);
        builder.Property(x => x.ActivityCategoryId).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();

        builder.HasOne(x => x.ActivityCategory)
               .WithMany()
               .HasForeignKey(x => x.ActivityCategoryId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.ActivityCategoryId);
        builder.HasIndex(x => new { x.ActivityCategoryId, x.ArName }).IsUnique().HasFilter("is_deleted = false");
        builder.HasIndex(x => new { x.ActivityCategoryId, x.EnName }).IsUnique().HasFilter("is_deleted = false");
    }
}
