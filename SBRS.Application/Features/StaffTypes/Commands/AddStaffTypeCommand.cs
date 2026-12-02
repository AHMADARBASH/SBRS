using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.StaffTypes.DTOs;
using SBRS.Application.Features.StaffTypes.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.StaffTypes.Commands;

public sealed record AddStaffTypeCommand(string ArName, string EnName) : IRequest<StaffTypeDto>;

public sealed class AddStaffTypeCommandValidator : AbstractValidator<AddStaffTypeCommand>
{
    public AddStaffTypeCommandValidator()
    {
        RuleFor(x => x.ArName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.EnName).NotEmpty().MaximumLength(100);
    }
}

public sealed class AddStaffTypeCommandHandler(IStaffTypeRepository staffTypes, IUnitOfWork uow)
    : IRequestHandler<AddStaffTypeCommand, StaffTypeDto>
{
    public async Task<StaffTypeDto> Handle(AddStaffTypeCommand c, CancellationToken ct)
    {
        var arName = c.ArName.Trim();
        var enName = c.EnName.Trim();

        if (await staffTypes.ArNameExistsAsync(arName, null, ct))
            throw new ConflictException($"Staff type '{arName}' already exists.");

        if (await staffTypes.EnNameExistsAsync(enName, null, ct))
            throw new ConflictException($"Staff type '{enName}' already exists.");

        var staffType = new StaffTypeEntity(arName, enName);
        await staffTypes.AddAsync(staffType, ct);
        await uow.SaveChangesAsync(ct);

        return staffType.ToDto();
    }
}
