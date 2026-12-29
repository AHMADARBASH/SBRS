using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SBRS.Domain.Entities;

namespace SBRS.Infrastructure.Persistence.Configurations;

public class BeneficiaryLabTestConfiguration : IEntityTypeConfiguration<BeneficiaryLabTestEntity>
{
    public void Configure(EntityTypeBuilder<BeneficiaryLabTestEntity> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.BeneficiaryConsultationId).IsRequired();
        builder.Property(x => x.LabTestId).IsRequired();
        builder.Property(x => x.IsActive).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();

        builder.HasOne(x => x.BeneficiaryConsultation).WithMany(c => c.LabTests)
            .HasForeignKey(x => x.BeneficiaryConsultationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.LabTest).WithMany()
            .HasForeignKey(x => x.LabTestId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.BeneficiaryConsultationId, x.LabTestId }).IsUnique();
        builder.HasIndex(x => x.LabTestId);
    }
}
