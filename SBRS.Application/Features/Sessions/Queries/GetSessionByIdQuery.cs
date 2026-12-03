using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.Sessions.DTOs;
using SBRS.Application.Features.Sessions.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Sessions.Queries;

public sealed record GetSessionByIdQuery(Guid Id, Guid FacilityId) : IRequest<SessionDto>;

public sealed class GetSessionByIdQueryValidator : AbstractValidator<GetSessionByIdQuery>
{
    public GetSessionByIdQueryValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.FacilityId).NotEmpty();
    }
}

public sealed class GetSessionByIdQueryHandler(ISessionRepository sessions)
    : IRequestHandler<GetSessionByIdQuery, SessionDto>
{
    public async Task<SessionDto> Handle(GetSessionByIdQuery q, CancellationToken ct)
    {
        var session = await sessions.GetByIdAsync(q.Id, q.FacilityId, ct)
                      ?? throw new NotFoundException(nameof(SessionEntity), q.Id);

        return session.ToDto();
    }
}
