using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SBRS.Domain.Entities;

namespace SBRS.Infrastructure.Persistence.Configurations;

public class BeneficiaryEwarsConfiguration : IEntityTypeConfiguration<BeneficiaryEwarsEntity>
{
    public void Configure(EntityTypeBuilder<BeneficiaryEwarsEntity> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.BeneficiaryConsultationId).IsRequired();
        builder.Property(x => x.EwarsId).IsRequired();
        builder.Property(x => x.IsActive).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();

        builder.HasOne(x => x.BeneficiaryConsultation).WithMany(c => c.Ewars)
            .HasForeignKey(x => x.BeneficiaryConsultationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Ewars).WithMany()
            .HasForeignKey(x => x.EwarsId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.BeneficiaryConsultationId, x.EwarsId }).IsUnique();
        builder.HasIndex(x => x.EwarsId);
    }
}
