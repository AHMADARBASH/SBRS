using SBRS.Domain.Common;
using SBRS.Domain.Exceptions;

namespace SBRS.Domain.Entities;

public class BeneficiaryMedicalServiceEntity : BaseEntity
{
    private BeneficiaryMedicalServiceEntity() { }   // EF

    public BeneficiaryMedicalServiceEntity(Guid beneficiaryConsultationId, Guid medicalServiceId)
    {
        if (beneficiaryConsultationId == Guid.Empty)
            throw new DomainException("Consultation is required.");
        if (medicalServiceId == Guid.Empty)
            throw new DomainException("Medical service is required.");

        BeneficiaryConsultationId = beneficiaryConsultationId;
        MedicalServiceId = medicalServiceId;
        IsActive = true;
    }

    public Guid BeneficiaryConsultationId { get; private set; }   // immutable
    public Guid MedicalServiceId { get; private set; }            // immutable
    public bool IsActive { get; private set; } = true;

    public BeneficiaryConsultationEntity BeneficiaryConsultation { get; private set; } = default!;
    public MedicalServiceEntity MedicalService { get; private set; } = default!;

    public void Activate()
    {
        if (IsActive)
            throw new DomainException("The consultation medical service is already activated.");

        IsActive = true;
    }

    public void Deactivate()
    {
        if (!IsActive)
            throw new DomainException("The consultation medical service is already deactivated.");

        IsActive = false;
    }
}
