using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Domain.Entities;
using SBRS.Domain.Exceptions;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.FacilityCategories.Commands;

public sealed record DeleteFacilityCategoryCommand(Guid Id) : IRequest;

public sealed class DeleteFacilityCategoryCommandValidator : AbstractValidator<DeleteFacilityCategoryCommand>
{
    public DeleteFacilityCategoryCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}

public sealed class DeleteFacilityCategoryCommandHandler(
    IFacilityCategoryRepository facilityCategories,
    IActivityCategoryRepository activityCategories,
    IUnitOfWork uow)
    : IRequestHandler<DeleteFacilityCategoryCommand>
{
    public async Task Handle(DeleteFacilityCategoryCommand c, CancellationToken ct)
    {
        var facilityCategory = await facilityCategories.GetByIdTrackedAsync(c.Id, ct)
                               ?? throw new NotFoundException(nameof(FacilityCategoryEntity), c.Id);

        if (await facilityCategories.HasFacilitiesAsync(c.Id, ct))
            throw new ConflictException(
                "The facility category cannot be deleted while it still has facilities.");

        if (await activityCategories.ExistsForFacilityCategoryAsync(c.Id, ct))
            throw new ConflictException(
                "The facility category cannot be deleted while it still has activity categories.");

        facilityCategory.Delete();
        await uow.SaveChangesAsync(ct);
    }
}
