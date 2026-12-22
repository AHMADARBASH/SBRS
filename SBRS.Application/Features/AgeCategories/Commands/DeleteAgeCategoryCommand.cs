using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.AgeCategories.Commands;

public sealed record DeleteAgeCategoryCommand(Guid Id) : IRequest;

public sealed class DeleteAgeCategoryCommandValidator : AbstractValidator<DeleteAgeCategoryCommand>
{
    public DeleteAgeCategoryCommandValidator() => RuleFor(x => x.Id).NotEmpty();
}

public sealed class DeleteAgeCategoryCommandHandler(IAgeCategoryRepository categories, IUnitOfWork uow)
    : IRequestHandler<DeleteAgeCategoryCommand>
{
    public async Task Handle(DeleteAgeCategoryCommand c, CancellationToken ct)
    {
        var category = await categories.GetByIdTrackedAsync(c.Id, ct)
                       ?? throw new NotFoundException(nameof(AgeCategoryEntity), c.Id);

        await categories.DeleteAsync(category, ct);
        await uow.SaveChangesAsync(ct);
    }
}
