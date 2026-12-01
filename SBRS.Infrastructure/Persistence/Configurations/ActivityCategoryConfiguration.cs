using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SBRS.Domain.Entities;

namespace SBRS.Infrastructure.Persistence.Configurations;

public class ActivityCategoryConfiguration : IEntityTypeConfiguration<ActivityCategoryEntity>
{
    public void Configure(EntityTypeBuilder<ActivityCategoryEntity> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.ArName).IsRequired().HasMaxLength(200);
        builder.Property(x => x.EnName).IsRequired().HasMaxLength(200);
        builder.Property(x => x.IsActive).IsRequired();
        builder.Property(x => x.IsDeleted).IsRequired();
        builder.Property(x => x.IsOneDay).IsRequired();
        builder.Property(x => x.FacilityCategoryId).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();

        builder.HasOne(x => x.FacilityCategory)
               .WithMany()
               .HasForeignKey(x => x.FacilityCategoryId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.FacilityCategoryId);
        builder.HasIndex(x => new { x.FacilityCategoryId, x.ArName }).IsUnique().HasFilter("is_deleted = false");
        builder.HasIndex(x => new { x.FacilityCategoryId, x.EnName }).IsUnique().HasFilter("is_deleted = false");
    }
}
