using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.StaffTypes.Commands;

public sealed record DeleteStaffTypeCommand(Guid Id) : IRequest;

public sealed class DeleteStaffTypeCommandValidator : AbstractValidator<DeleteStaffTypeCommand>
{
    public DeleteStaffTypeCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}

public sealed class DeleteStaffTypeCommandHandler(
    IStaffTypeRepository staffTypes,
    IStaffRepository staff,
    IUnitOfWork uow)
    : IRequestHandler<DeleteStaffTypeCommand>
{
    public async Task Handle(DeleteStaffTypeCommand c, CancellationToken ct)
    {
        var staffType = await staffTypes.GetByIdAsync(c.Id, ct)
                        ?? throw new NotFoundException(nameof(StaffTypeEntity), c.Id);

        if (await staff.HasActiveStaffAsync(c.Id, ct))
            throw new ConflictException(
                "The staff type cannot be deactivated while active staff members use it.");

        staffType.Delete();
        await uow.SaveChangesAsync(ct);
    }
}
