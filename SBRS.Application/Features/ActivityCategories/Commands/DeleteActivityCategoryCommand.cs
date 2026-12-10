using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Domain.Entities;
using SBRS.Domain.Exceptions;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.ActivityCategories.Commands;

public sealed record DeleteActivityCategoryCommand(Guid Id) : IRequest;

public sealed class DeleteActivityCategoryCommandValidator : AbstractValidator<DeleteActivityCategoryCommand>
{
    public DeleteActivityCategoryCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}

public sealed class DeleteActivityCategoryCommandHandler(
    IActivityCategoryRepository activityCategories,
    IActivityRepository activities,
    IUnitOfWork uow)
    : IRequestHandler<DeleteActivityCategoryCommand>
{
    public async Task Handle(DeleteActivityCategoryCommand c, CancellationToken ct)
    {
        var activityCategory = await activityCategories.GetByIdTrackedAsync(c.Id, ct)
                               ?? throw new NotFoundException(nameof(ActivityCategoryEntity), c.Id);

        if (await activities.ExistsForActivityCategoryAsync(c.Id, ct))
            throw new ConflictException(
                "The activity category cannot be deleted while it still has activities.");

        activityCategory.Delete();
        await uow.SaveChangesAsync(ct);
    }
}
