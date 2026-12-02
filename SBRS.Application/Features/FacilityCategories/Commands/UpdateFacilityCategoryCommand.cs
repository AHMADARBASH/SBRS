using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.FacilityCategories.DTOs;
using SBRS.Application.Features.FacilityCategories.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Exceptions;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.FacilityCategories.Commands;

public sealed record UpdateFacilityCategoryCommand(
    Guid Id, string ArName, string EnName, string Code, bool IsActive,
    IReadOnlyList<Guid>? CapabilityIds)
    : IRequest<FacilityCategoryDto>;

public sealed class UpdateFacilityCategoryCommandValidator : AbstractValidator<UpdateFacilityCategoryCommand>
{
    public UpdateFacilityCategoryCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.ArName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.EnName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
    }
}

public sealed class UpdateFacilityCategoryCommandHandler(
    IFacilityCategoryRepository facilityCategories,
    IFacilityCapabilityRepository capabilities,
    IUnitOfWork uow)
    : IRequestHandler<UpdateFacilityCategoryCommand, FacilityCategoryDto>
{
    public async Task<FacilityCategoryDto> Handle(UpdateFacilityCategoryCommand c, CancellationToken ct)
    {
        var facilityCategory = await facilityCategories.GetByIdTrackedAsync(c.Id, ct)
                               ?? throw new NotFoundException(nameof(FacilityCategoryEntity), c.Id);

        var code = c.Code.Trim();
        if (await facilityCategories.CodeExistsAsync(code, c.Id, ct))
            throw new ConflictException($"Facility category code '{code}' already exists.");

        facilityCategory.Update(facilityCategory.SectorId, c.ArName, c.EnName, code, c.IsActive);

        if (c.CapabilityIds is not null)
        {
            var capabilityIds = c.CapabilityIds.Distinct().ToList();
            if (capabilityIds.Count > 0 && !await capabilities.AllExistAsync(capabilityIds, ct))
                throw new DomainException("One or more selected capabilities do not exist.");

            await facilityCategories.SetCapabilitiesAsync(facilityCategory.Id, capabilityIds, ct);
        }

        await uow.SaveChangesAsync(ct);

        var updated = await facilityCategories.GetByIdAsync(facilityCategory.Id, ct)
                      ?? throw new NotFoundException(nameof(FacilityCategoryEntity), facilityCategory.Id);

        return updated.ToDto();
    }
}
