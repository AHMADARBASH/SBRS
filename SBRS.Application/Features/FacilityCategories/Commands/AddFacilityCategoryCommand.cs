using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.FacilityCategories.DTOs;
using SBRS.Application.Features.FacilityCategories.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Exceptions;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.FacilityCategories.Commands;

public sealed record AddFacilityCategoryCommand(string ArName, string EnName, string Code, Guid SectorId)
    : IRequest<FacilityCategoryDto>;

public sealed class AddFacilityCategoryCommandValidator : AbstractValidator<AddFacilityCategoryCommand>
{
    public AddFacilityCategoryCommandValidator()
    {
        RuleFor(x => x.ArName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.EnName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
        RuleFor(x => x.SectorId).NotEmpty();
    }
}

public sealed class AddFacilityCategoryCommandHandler(
    IFacilityCategoryRepository facilityCategories, IUnitOfWork uow)
    : IRequestHandler<AddFacilityCategoryCommand, FacilityCategoryDto>
{
    public async Task<FacilityCategoryDto> Handle(AddFacilityCategoryCommand c, CancellationToken ct)
    {
        if (!await facilityCategories.SectorExistsAsync(c.SectorId, ct))
            throw new DomainException("The selected sector does not exist.");

        var code = c.Code.Trim();
        if (await facilityCategories.CodeExistsAsync(code, null, ct))
            throw new ConflictException($"Facility category code '{code}' already exists.");

        var facilityCategory = new FacilityCategoryEntity(c.SectorId, c.ArName, c.EnName, code);
        await facilityCategories.AddAsync(facilityCategory, ct);
        await uow.SaveChangesAsync(ct);

        var created = await facilityCategories.GetByIdAsync(facilityCategory.Id, ct)
                      ?? throw new NotFoundException(nameof(FacilityCategoryEntity), facilityCategory.Id);

        return created.ToDto();
    }
}
