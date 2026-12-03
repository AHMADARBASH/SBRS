using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.Sessions.DTOs;
using SBRS.Application.Features.Sessions.Mappings;
using SBRS.Application.Features.Visits;
using SBRS.Domain.Entities;
using SBRS.Domain.Exceptions;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Sessions.Commands;

public sealed record CompleteSessionCommand(
    Guid Id,
    Guid FacilityId,
    string? Note) : IRequest<SessionDto>;

public sealed class CompleteSessionCommandValidator : AbstractValidator<CompleteSessionCommand>
{
    public CompleteSessionCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.FacilityId).NotEmpty();
    }
}

public sealed class CompleteSessionCommandHandler(
    ISessionRepository sessions,
    IUnitOfWork uow) : IRequestHandler<CompleteSessionCommand, SessionDto>
{
    public async Task<SessionDto> Handle(CompleteSessionCommand c, CancellationToken ct)
    {
        var entity = await sessions.GetByIdTrackedAsync(c.Id, c.FacilityId, ct)
                     ?? throw new NotFoundException(nameof(SessionEntity), c.Id);

        SessionRules.EnsureLogEditable(entity.ActivityLog);

        if (entity.Date > VisitsDate.Today)
            throw new DomainException("A future session cannot be completed.");

        entity.Complete(c.Note);
        await uow.SaveChangesAsync(ct);

        var updated = await sessions.GetByIdAsync(entity.Id, c.FacilityId, ct)
                      ?? throw new NotFoundException(nameof(SessionEntity), entity.Id);

        return updated.ToDto();
    }
}
