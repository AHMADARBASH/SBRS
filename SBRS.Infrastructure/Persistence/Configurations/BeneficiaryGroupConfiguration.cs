using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SBRS.Domain.Entities;

namespace SBRS.Infrastructure.Persistence.Configurations;

public class BeneficiaryGroupConfiguration : IEntityTypeConfiguration<BeneficiaryGroupEntity>
{
    public void Configure(EntityTypeBuilder<BeneficiaryGroupEntity> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.BeneficiaryId).IsRequired();
        builder.Property(x => x.GroupId).IsRequired();
        builder.Property(x => x.FacilityId).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();

        // A beneficiary can be in at most one group per facility, enforced by the database.
        builder.HasIndex(x => new { x.BeneficiaryId, x.FacilityId }).IsUnique();
        builder.HasIndex(x => x.GroupId); // member lookup and group hard delete

        builder.HasOne(x => x.Group).WithMany()
            .HasForeignKey(x => x.GroupId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Beneficiary).WithMany()
            .HasForeignKey(x => x.BeneficiaryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<FacilityEntity>().WithMany()
            .HasForeignKey(x => x.FacilityId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
