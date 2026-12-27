using SBRS.Application.Features.Beneficiaries.DTOs;

namespace SBRS.Application.Features.Groups.DTOs;

public sealed record BeneficiaryGroupDto(
    Guid Id,
    GroupDto Group,
    BeneficiaryListItemDto Beneficiary);
