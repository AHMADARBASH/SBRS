using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.ActivityLogs.DTOs;
using SBRS.Application.Features.ActivityLogs.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.ActivityLogs.Queries;

public sealed record GetActivityLogByIdQuery(Guid Id, Guid FacilityId) : IRequest<ActivityLogDto>;

public sealed class GetActivityLogByIdQueryValidator : AbstractValidator<GetActivityLogByIdQuery>
{
    public GetActivityLogByIdQueryValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.FacilityId).NotEmpty();
    }
}

public sealed class GetActivityLogByIdQueryHandler(IActivityLogRepository activityLogs)
    : IRequestHandler<GetActivityLogByIdQuery, ActivityLogDto>
{
    public async Task<ActivityLogDto> Handle(GetActivityLogByIdQuery q, CancellationToken ct)
    {
        var activityLog = await activityLogs.GetByIdAsync(q.Id, q.FacilityId, ct)
                          ?? throw new NotFoundException(nameof(ActivityLogEntity), q.Id);

        return activityLog.ToDto();
    }
}
