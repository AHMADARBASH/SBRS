using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.ActivityLogs.Commands;

public sealed record DeleteActivityLogCommand(Guid Id, Guid FacilityId) : IRequest;

public sealed class DeleteActivityLogCommandValidator : AbstractValidator<DeleteActivityLogCommand>
{
    public DeleteActivityLogCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.FacilityId).NotEmpty();
    }
}

public sealed class DeleteActivityLogCommandHandler(
    IActivityLogRepository activityLogs, IUnitOfWork uow)
    : IRequestHandler<DeleteActivityLogCommand>
{
    public async Task Handle(DeleteActivityLogCommand c, CancellationToken ct)
    {
        var entity = await activityLogs.GetByIdTrackedAsync(c.Id, c.FacilityId, ct)
                     ?? throw new NotFoundException(nameof(ActivityLogEntity), c.Id);

        entity.Delete();
        await uow.SaveChangesAsync(ct);
    }
}
