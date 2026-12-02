using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SBRS.Domain.Entities;

namespace SBRS.Infrastructure.Persistence.Configurations;

public class StaffTypeConfiguration : IEntityTypeConfiguration<StaffTypeEntity>
{
    public void Configure(EntityTypeBuilder<StaffTypeEntity> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.ArName).IsRequired().HasMaxLength(100).HasColumnType("citext");
        builder.Property(x => x.EnName).IsRequired().HasMaxLength(100).HasColumnType("citext");
        builder.Property(x => x.IsActive).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();

        builder.HasIndex(x => x.ArName).IsUnique();
        builder.HasIndex(x => x.EnName).IsUnique();
    }
}
