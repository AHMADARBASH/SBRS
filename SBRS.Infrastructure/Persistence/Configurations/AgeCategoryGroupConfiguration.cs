using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SBRS.Domain.Entities;

namespace SBRS.Infrastructure.Persistence.Configurations;

public class AgeCategoryGroupConfiguration : IEntityTypeConfiguration<AgeCategoryGroupEntity>
{
    public void Configure(EntityTypeBuilder<AgeCategoryGroupEntity> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.ArName).IsRequired().HasMaxLength(200);
        builder.Property(x => x.EnName).IsRequired().HasMaxLength(200);
        builder.Property(x => x.IsActive).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();

        builder.HasIndex(x => x.ArName).IsUnique();
        builder.HasIndex(x => x.EnName).IsUnique();
    }
}
