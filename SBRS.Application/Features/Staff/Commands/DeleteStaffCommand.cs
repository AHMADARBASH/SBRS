using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Staff.Commands;

public sealed record DeleteStaffCommand(Guid Id, Guid FacilityId) : IRequest;

public sealed class DeleteStaffCommandValidator : AbstractValidator<DeleteStaffCommand>
{
    public DeleteStaffCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.FacilityId).NotEmpty();
    }
}

public sealed class DeleteStaffCommandHandler(
    IStaffRepository staff, IUnitOfWork uow) : IRequestHandler<DeleteStaffCommand>
{
    public async Task Handle(DeleteStaffCommand c, CancellationToken ct)
    {
        var entity = await staff.GetByIdTrackedAsync(c.Id, c.FacilityId, ct)
                     ?? throw new NotFoundException(nameof(StaffEntity), c.Id);

        entity.Delete();
        await uow.SaveChangesAsync(ct);
    }
}
