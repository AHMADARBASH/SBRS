using SBRS.Domain.Common;
using SBRS.Domain.Exceptions;

namespace SBRS.Domain.Entities;

public class BeneficiaryLabTestEntity : BaseEntity
{
    private BeneficiaryLabTestEntity() { }   // EF

    public BeneficiaryLabTestEntity(Guid beneficiaryConsultationId, Guid labTestId)
    {
        if (beneficiaryConsultationId == Guid.Empty)
            throw new DomainException("Consultation is required.");
        if (labTestId == Guid.Empty)
            throw new DomainException("Lab test is required.");

        BeneficiaryConsultationId = beneficiaryConsultationId;
        LabTestId = labTestId;
        IsActive = true;
    }

    public Guid BeneficiaryConsultationId { get; private set; }   // immutable
    public Guid LabTestId { get; private set; }                   // immutable
    public bool IsActive { get; private set; } = true;

    public BeneficiaryConsultationEntity BeneficiaryConsultation { get; private set; } = default!;
    public LabTestEntity LabTest { get; private set; } = default!;

    public void Activate()
    {
        if (IsActive)
            throw new DomainException("The consultation lab test link is already active.");

        IsActive = true;
    }

    public void Deactivate()
    {
        if (!IsActive)
            throw new DomainException("The consultation lab test link is already deactivated.");

        IsActive = false;
    }
}
