using SBRS.Domain.Common;
using SBRS.Domain.Exceptions;

namespace SBRS.Domain.Entities;

public class BeneficiaryEwarsEntity : BaseEntity
{
    private BeneficiaryEwarsEntity() { }   // EF

    public BeneficiaryEwarsEntity(Guid beneficiaryConsultationId, Guid ewarsId)
    {
        if (beneficiaryConsultationId == Guid.Empty)
            throw new DomainException("Consultation is required.");
        if (ewarsId == Guid.Empty)
            throw new DomainException("EWARS is required.");

        BeneficiaryConsultationId = beneficiaryConsultationId;
        EwarsId = ewarsId;
        IsActive = true;
    }

    public Guid BeneficiaryConsultationId { get; private set; }   // immutable
    public Guid EwarsId { get; private set; }                     // immutable
    public bool IsActive { get; private set; } = true;

    public BeneficiaryConsultationEntity BeneficiaryConsultation { get; private set; } = default!;
    public EwarsEntity Ewars { get; private set; } = default!;

    public void Activate()
    {
        if (IsActive)
            throw new DomainException("The consultation EWARS link is already active.");

        IsActive = true;
    }

    public void Deactivate()
    {
        if (!IsActive)
            throw new DomainException("The consultation EWARS link is already deactivated.");

        IsActive = false;
    }
}
