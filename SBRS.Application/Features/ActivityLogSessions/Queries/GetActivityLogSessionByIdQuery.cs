using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.ActivityLogSessions.DTOs;
using SBRS.Application.Features.ActivityLogSessions.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.ActivityLogSessions.Queries;

public sealed record GetActivityLogSessionByIdQuery(Guid Id, Guid FacilityId)
    : IRequest<ActivityLogSessionDto>;

public sealed class GetActivityLogSessionByIdQueryValidator
    : AbstractValidator<GetActivityLogSessionByIdQuery>
{
    public GetActivityLogSessionByIdQueryValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.FacilityId).NotEmpty();
    }
}

public sealed class GetActivityLogSessionByIdQueryHandler(
    IActivityLogSessionRepository sessions)
    : IRequestHandler<GetActivityLogSessionByIdQuery, ActivityLogSessionDto>
{
    public async Task<ActivityLogSessionDto> Handle(
        GetActivityLogSessionByIdQuery q, CancellationToken ct)
    {
        var session = await sessions.GetByIdAsync(q.Id, q.FacilityId, ct)
                      ?? throw new NotFoundException(nameof(ActivityLogSessionEntity), q.Id);

        return session.ToDto();
    }
}
