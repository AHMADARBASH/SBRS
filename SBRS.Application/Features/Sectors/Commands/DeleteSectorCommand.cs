using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Domain.Entities;
using SBRS.Domain.Exceptions;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Sectors.Commands;

public sealed record DeleteSectorCommand(Guid Id) : IRequest;

public sealed class DeleteSectorCommandValidator : AbstractValidator<DeleteSectorCommand>
{
    public DeleteSectorCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}

public sealed class DeleteSectorCommandHandler(
    ISectorRepository sectors, IActivityCategoryRepository activityCategories, IUnitOfWork uow)
    : IRequestHandler<DeleteSectorCommand>
{
    public async Task Handle(DeleteSectorCommand c, CancellationToken ct)
    {
        var sector = await sectors.GetByIdTrackedAsync(c.Id, ct)
                     ?? throw new NotFoundException(nameof(SectorEntity), c.Id);

        if (await sectors.HasFacilitiesAsync(c.Id, ct))
            throw new DomainException(
                "The sector cannot be deleted while it still has facilities.");

        if (await activityCategories.ExistsForSectorAsync(c.Id, ct))
            throw new DomainException(
                "The sector cannot be deleted while it still has activity categories.");

        sector.Delete();
        await uow.SaveChangesAsync(ct);
    }
}
