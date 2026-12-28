using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SBRS.Domain.Entities;

namespace SBRS.Infrastructure.Persistence.Configurations;

public class BeneficiaryMedicalServiceConfiguration
    : IEntityTypeConfiguration<BeneficiaryMedicalServiceEntity>
{
    public void Configure(EntityTypeBuilder<BeneficiaryMedicalServiceEntity> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.BeneficiaryConsultationId).IsRequired();
        builder.Property(x => x.MedicalServiceId).IsRequired();
        builder.Property(x => x.IsActive).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();

        builder.HasOne(x => x.BeneficiaryConsultation).WithMany(c => c.MedicalServices)
            .HasForeignKey(x => x.BeneficiaryConsultationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.MedicalService).WithMany()
            .HasForeignKey(x => x.MedicalServiceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.BeneficiaryConsultationId, x.MedicalServiceId }).IsUnique();
        builder.HasIndex(x => x.MedicalServiceId);
    }
}
