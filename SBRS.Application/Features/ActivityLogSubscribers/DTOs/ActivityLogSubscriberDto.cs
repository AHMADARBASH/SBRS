using SBRS.Application.Features.ActivityLogs.DTOs;
using SBRS.Application.Features.Beneficiaries.DTOs;

namespace SBRS.Application.Features.ActivityLogSubscribers.DTOs;

public sealed record ActivityLogSubscriberDto(
    Guid Id,
    BeneficiaryListItemDto Beneficiary,
    ActivityLogDto ActivityLog,
    DateTime CreatedAt,
    bool IsActive);
