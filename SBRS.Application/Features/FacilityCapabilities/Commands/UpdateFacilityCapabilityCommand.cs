using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.FacilityCapabilities.DTOs;
using SBRS.Application.Features.FacilityCapabilities.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.FacilityCapabilities.Commands;

public sealed record UpdateFacilityCapabilityCommand(Guid Id, string ArName, string EnName)
    : IRequest<FacilityCapabilityDto>;

public sealed class UpdateFacilityCapabilityCommandValidator : AbstractValidator<UpdateFacilityCapabilityCommand>
{
    public UpdateFacilityCapabilityCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.ArName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.EnName).NotEmpty().MaximumLength(200);
    }
}

public sealed class UpdateFacilityCapabilityCommandHandler(
    IFacilityCapabilityRepository capabilities, IUnitOfWork uow)
    : IRequestHandler<UpdateFacilityCapabilityCommand, FacilityCapabilityDto>
{
    public async Task<FacilityCapabilityDto> Handle(UpdateFacilityCapabilityCommand c, CancellationToken ct)
    {
        var capability = await capabilities.GetByIdAsync(c.Id, ct)
                         ?? throw new NotFoundException(nameof(FacilityCapabilityEntity), c.Id);

        var arName = c.ArName.Trim();
        var enName = c.EnName.Trim();

        if (await capabilities.ArNameExistsAsync(arName, c.Id, ct))
            throw new ConflictException($"Facility capability '{arName}' already exists.");

        if (await capabilities.EnNameExistsAsync(enName, c.Id, ct))
            throw new ConflictException($"Facility capability '{enName}' already exists.");

        capability.Update(arName, enName);
        await uow.SaveChangesAsync(ct);

        return capability.ToDto();
    }
}
