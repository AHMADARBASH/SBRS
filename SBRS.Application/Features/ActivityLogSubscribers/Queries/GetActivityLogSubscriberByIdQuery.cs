using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.ActivityLogSubscribers.DTOs;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.ActivityLogSubscribers.Queries;

public sealed record GetActivityLogSubscriberByIdQuery(Guid Id, Guid FacilityId)
    : IRequest<ActivityLogSubscriberDto>;

public sealed class GetActivityLogSubscriberByIdQueryValidator
    : AbstractValidator<GetActivityLogSubscriberByIdQuery>
{
    public GetActivityLogSubscriberByIdQueryValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.FacilityId).NotEmpty();
    }
}

public sealed class GetActivityLogSubscriberByIdQueryHandler(
    IActivityLogSubscriberRepository activityLogSubscribers,
    IBeneficiaryIdentityRepository identities,
    IGeographyRepository geography)
    : IRequestHandler<GetActivityLogSubscriberByIdQuery, ActivityLogSubscriberDto>
{
    public async Task<ActivityLogSubscriberDto> Handle(
        GetActivityLogSubscriberByIdQuery q, CancellationToken ct)
    {
        var subscriber = await activityLogSubscribers.GetByIdAsync(q.Id, q.FacilityId, ct)
                         ?? throw new NotFoundException(nameof(ActivityLogSubscriberEntity), q.Id);

        var dtos = await ActivityLogSubscriberDtoBuilder.BuildAsync(
            [subscriber], identities, geography, ct);
        return dtos[0];
    }
}
