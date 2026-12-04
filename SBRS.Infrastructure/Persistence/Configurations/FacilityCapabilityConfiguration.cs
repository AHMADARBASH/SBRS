using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SBRS.Domain.Entities;

namespace SBRS.Infrastructure.Persistence.Configurations;

public class FacilityCapabilityConfiguration : IEntityTypeConfiguration<FacilityCapabilityEntity>
{
    public void Configure(EntityTypeBuilder<FacilityCapabilityEntity> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.ArName).IsRequired().HasMaxLength(200);
        builder.Property(x => x.EnName).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Code).IsRequired().HasMaxLength(50);

        builder.HasIndex(x => x.ArName).IsUnique();
        builder.HasIndex(x => x.EnName).IsUnique();
        builder.HasIndex(x => x.Code).IsUnique();
    }
}
