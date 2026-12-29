using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SBRS.Domain.Entities;

namespace SBRS.Infrastructure.Persistence.Configurations;

public class BeneficiaryXRayConfiguration : IEntityTypeConfiguration<BeneficiaryXRayEntity>
{
    public void Configure(EntityTypeBuilder<BeneficiaryXRayEntity> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.BeneficiaryConsultationId).IsRequired();
        builder.Property(x => x.XRayId).IsRequired();
        builder.Property(x => x.IsActive).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();

        builder.HasOne(x => x.BeneficiaryConsultation).WithMany(c => c.XRays)
            .HasForeignKey(x => x.BeneficiaryConsultationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.XRay).WithMany()
            .HasForeignKey(x => x.XRayId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.BeneficiaryConsultationId, x.XRayId }).IsUnique();
        builder.HasIndex(x => x.XRayId);
    }
}
