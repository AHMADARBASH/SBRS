using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.Subscribers.DTOs;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Subscribers.Queries;

public sealed record GetSubscriberByIdQuery(Guid Id, Guid FacilityId) : IRequest<SubscriberDto>;

public sealed class GetSubscriberByIdQueryValidator : AbstractValidator<GetSubscriberByIdQuery>
{
    public GetSubscriberByIdQueryValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.FacilityId).NotEmpty();
    }
}

public sealed class GetSubscriberByIdQueryHandler(
    ISubscriberRepository subscribers,
    IBeneficiaryIdentityRepository identities,
    IGeographyRepository geography)
    : IRequestHandler<GetSubscriberByIdQuery, SubscriberDto>
{
    public async Task<SubscriberDto> Handle(GetSubscriberByIdQuery q, CancellationToken ct)
    {
        var subscriber = await subscribers.GetByIdAsync(q.Id, q.FacilityId, ct)
                         ?? throw new NotFoundException(nameof(SubscriberEntity), q.Id);

        var dtos = await SubscriberDtoBuilder.BuildAsync([subscriber], identities, geography, ct);
        return dtos[0];
    }
}
