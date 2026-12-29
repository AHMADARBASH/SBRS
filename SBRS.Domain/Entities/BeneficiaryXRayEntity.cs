using SBRS.Domain.Common;
using SBRS.Domain.Exceptions;

namespace SBRS.Domain.Entities;

public class BeneficiaryXRayEntity : BaseEntity
{
    private BeneficiaryXRayEntity() { }   // EF

    public BeneficiaryXRayEntity(Guid beneficiaryConsultationId, Guid xRayId)
    {
        if (beneficiaryConsultationId == Guid.Empty)
            throw new DomainException("Consultation is required.");
        if (xRayId == Guid.Empty)
            throw new DomainException("X-ray is required.");

        BeneficiaryConsultationId = beneficiaryConsultationId;
        XRayId = xRayId;
        IsActive = true;
    }

    public Guid BeneficiaryConsultationId { get; private set; }   // immutable
    public Guid XRayId { get; private set; }                      // immutable
    public bool IsActive { get; private set; } = true;

    public BeneficiaryConsultationEntity BeneficiaryConsultation { get; private set; } = default!;
    public XRayEntity XRay { get; private set; } = default!;

    public void Activate()
    {
        if (IsActive)
            throw new DomainException("The consultation x-ray link is already active.");

        IsActive = true;
    }

    public void Deactivate()
    {
        if (!IsActive)
            throw new DomainException("The consultation x-ray link is already deactivated.");

        IsActive = false;
    }
}
