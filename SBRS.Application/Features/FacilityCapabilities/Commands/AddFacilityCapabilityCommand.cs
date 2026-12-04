using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.FacilityCapabilities.DTOs;
using SBRS.Application.Features.FacilityCapabilities.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.FacilityCapabilities.Commands;

public sealed record AddFacilityCapabilityCommand(string ArName, string EnName, string Code)
    : IRequest<FacilityCapabilityDto>;

public sealed class AddFacilityCapabilityCommandValidator : AbstractValidator<AddFacilityCapabilityCommand>
{
    public AddFacilityCapabilityCommandValidator()
    {
        RuleFor(x => x.ArName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.EnName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
    }
}

public sealed class AddFacilityCapabilityCommandHandler(
    IFacilityCapabilityRepository capabilities, IUnitOfWork uow)
    : IRequestHandler<AddFacilityCapabilityCommand, FacilityCapabilityDto>
{
    public async Task<FacilityCapabilityDto> Handle(AddFacilityCapabilityCommand c, CancellationToken ct)
    {
        var arName = c.ArName.Trim();
        var enName = c.EnName.Trim();
        var code = c.Code.Trim();

        if (await capabilities.ArNameExistsAsync(arName, null, ct))
            throw new ConflictException($"Facility capability '{arName}' already exists.");

        if (await capabilities.EnNameExistsAsync(enName, null, ct))
            throw new ConflictException($"Facility capability '{enName}' already exists.");

        if (await capabilities.CodeExistsAsync(code, null, ct))
            throw new ConflictException($"Facility capability code '{code}' already exists.");

        var capability = new FacilityCapabilityEntity(arName, enName, code);
        await capabilities.AddAsync(capability, ct);
        await uow.SaveChangesAsync(ct);

        return capability.ToDto();
    }
}
