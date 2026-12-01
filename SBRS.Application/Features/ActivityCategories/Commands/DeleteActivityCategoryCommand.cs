using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Domain.Entities;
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
    IActivityCategoryRepository activityCategories, IUnitOfWork uow)
    : IRequestHandler<DeleteActivityCategoryCommand>
{
    public async Task Handle(DeleteActivityCategoryCommand c, CancellationToken ct)
    {
        var activityCategory = await activityCategories.GetByIdTrackedAsync(c.Id, ct)
                               ?? throw new NotFoundException(nameof(ActivityCategoryEntity), c.Id);

        activityCategory.Delete();
        await uow.SaveChangesAsync(ct);
    }
}
