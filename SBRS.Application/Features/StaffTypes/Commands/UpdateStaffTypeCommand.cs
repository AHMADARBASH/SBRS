using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.StaffTypes.DTOs;
using SBRS.Application.Features.StaffTypes.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.StaffTypes.Commands;

public sealed record UpdateStaffTypeCommand(Guid Id, string ArName, string EnName, bool IsActive)
    : IRequest<StaffTypeDto>;

public sealed class UpdateStaffTypeCommandValidator : AbstractValidator<UpdateStaffTypeCommand>
{
    public UpdateStaffTypeCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.ArName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.EnName).NotEmpty().MaximumLength(100);
    }
}

public sealed class UpdateStaffTypeCommandHandler(IStaffTypeRepository staffTypes, IUnitOfWork uow)
    : IRequestHandler<UpdateStaffTypeCommand, StaffTypeDto>
{
    public async Task<StaffTypeDto> Handle(UpdateStaffTypeCommand c, CancellationToken ct)
    {
        var staffType = await staffTypes.GetByIdAsync(c.Id, ct)
                        ?? throw new NotFoundException(nameof(StaffTypeEntity), c.Id);

        var arName = c.ArName.Trim();
        var enName = c.EnName.Trim();

        if (await staffTypes.ArNameExistsAsync(arName, c.Id, ct))
            throw new ConflictException($"Staff type '{arName}' already exists.");

        if (await staffTypes.EnNameExistsAsync(enName, c.Id, ct))
            throw new ConflictException($"Staff type '{enName}' already exists.");

        staffType.Update(arName, enName, c.IsActive);
        await uow.SaveChangesAsync(ct);

        return staffType.ToDto();
    }
}
