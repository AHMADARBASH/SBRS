using SBRS.Application.Features.Facilities.DTOs;

namespace SBRS.Application.Features.Visits.DTOs;

public sealed record VisitDto(
    Guid Id,
    Guid BeneficiaryId,
    FacilityDto Facility,
    string BeneficiaryFullCode,
    string BeneficiaryFirstName,
    string BeneficiaryLastName,
    DateOnly VisitDate,
    decimal? Weight,
    decimal? Height,
    bool? IsPregnant);
