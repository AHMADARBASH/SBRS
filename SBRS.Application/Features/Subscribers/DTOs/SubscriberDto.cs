using SBRS.Application.Features.ActivityLogs.DTOs;
using SBRS.Application.Features.Beneficiaries.DTOs;

namespace SBRS.Application.Features.Subscribers.DTOs;

public sealed record SubscriberDto(
    Guid Id,
    BeneficiaryListItemDto Beneficiary,
    ActivityLogDto ActivityLog);
