using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.Activities.DTOs;
using SBRS.Application.Features.Activities.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Activities.Commands;

public sealed record UpdateActivityCommand(
    Guid Id, string ArName, string EnName, bool IsActive, string? Details)
    : IRequest<ActivityDto>;

public sealed class UpdateActivityCommandValidator : AbstractValidator<UpdateActivityCommand>
{
    public UpdateActivityCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.ArName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.EnName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Details).MaximumLength(4000);
    }
}

public sealed class UpdateActivityCommandHandler(IActivityRepository activities, IUnitOfWork uow)
    : IRequestHandler<UpdateActivityCommand, ActivityDto>
{
    public async Task<ActivityDto> Handle(UpdateActivityCommand c, CancellationToken ct)
    {
        var activity = await activities.GetByIdTrackedAsync(c.Id, ct)
                       ?? throw new NotFoundException(nameof(ActivityEntity), c.Id);

        var arName = c.ArName.Trim();
        if (await activities.ArNameExistsAsync(activity.ActivityCategoryId, arName, c.Id, ct))
            throw new ConflictException(
                $"Activity '{arName}' already exists in the selected activity category.");

        var enName = c.EnName.Trim();
        if (await activities.EnNameExistsAsync(activity.ActivityCategoryId, enName, c.Id, ct))
            throw new ConflictException(
                $"Activity '{enName}' already exists in the selected activity category.");

        activity.Update(arName, enName, c.IsActive, c.Details);
        await uow.SaveChangesAsync(ct);

        var updated = await activities.GetByIdAsync(activity.Id, ct)
                      ?? throw new NotFoundException(nameof(ActivityEntity), activity.Id);

        return updated.ToDto();
    }
}
