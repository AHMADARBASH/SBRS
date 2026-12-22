using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SBRS.Domain.Entities;

namespace SBRS.Infrastructure.Persistence.Configurations;

public class AgeCategoryConfiguration : IEntityTypeConfiguration<AgeCategoryEntity>
{
    public void Configure(EntityTypeBuilder<AgeCategoryEntity> builder)
    {
        builder.HasKey(x => x.Id);

        // "from" and "to" are reserved words in PostgreSQL and must be quoted.
        // Use the entity-level overload so no ToTable call overrides the snake_case convention.
#pragma warning disable CS0618
        builder.HasCheckConstraint("ck_age_categories_from_non_negative", "\"from\" >= 0");
        builder.HasCheckConstraint("ck_age_categories_to_ge_from", "\"to\" >= \"from\"");
#pragma warning restore CS0618

        builder.Property(x => x.ArName).IsRequired().HasMaxLength(200);
        builder.Property(x => x.EnName).IsRequired().HasMaxLength(200);
        builder.Property(x => x.From).IsRequired();
        builder.Property(x => x.To).IsRequired();
        builder.Property(x => x.AgeCategoryGroupId).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();

        builder.HasOne(x => x.AgeCategoryGroup)
            .WithMany(g => g.AgeCategories)
            .HasForeignKey(x => x.AgeCategoryGroupId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.AgeCategoryGroupId);
        builder.HasIndex(x => new { x.AgeCategoryGroupId, x.ArName }).IsUnique();
        builder.HasIndex(x => new { x.AgeCategoryGroupId, x.EnName }).IsUnique();
    }
}
