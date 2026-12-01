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
        builder.Property(x => x.SectorId).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();

        builder.HasOne(x => x.Sector)
               .WithMany()
               .HasForeignKey(x => x.SectorId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.SectorId);
        builder.HasIndex(x => new { x.SectorId, x.ArName }).IsUnique().HasFilter("is_deleted = false");
        builder.HasIndex(x => new { x.SectorId, x.EnName }).IsUnique().HasFilter("is_deleted = false");
    }
}
