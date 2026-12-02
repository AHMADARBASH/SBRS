using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SBRS.Domain.Entities;

namespace SBRS.Infrastructure.Persistence.Configurations;

public class FacilityCategoryCapabilityConfiguration
    : IEntityTypeConfiguration<FacilityCategoryCapabilityEntity>
{
    public void Configure(EntityTypeBuilder<FacilityCategoryCapabilityEntity> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.FacilityCategoryId).IsRequired();
        builder.Property(x => x.FacilityCapabilityId).IsRequired();
        builder.Property(x => x.IsActive).IsRequired();

        builder.HasIndex(x => new { x.FacilityCategoryId, x.FacilityCapabilityId }).IsUnique();
        builder.HasIndex(x => x.FacilityCapabilityId);

        builder.HasOne<FacilityCategoryEntity>()
               .WithMany(c => c.Capabilities)
               .HasForeignKey(x => x.FacilityCategoryId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.FacilityCapability)
               .WithMany()
               .HasForeignKey(x => x.FacilityCapabilityId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
