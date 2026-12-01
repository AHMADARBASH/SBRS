using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.Facilities.DTOs;
using SBRS.Application.Features.Facilities.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Facilities.Commands;

// No Code here: the generated code is immutable, it is never recomputed on edit.
// No FacilityCategoryId either: the facility category is set when the facility is created and never changes.
public record UpdateFacilityCommand(Guid Id, Guid AreaId, Guid typeId, string ArName, string EnName)
    : IRequest<FacilityDto>;

public class UpdateFacilityCommandValidator : AbstractValidator<UpdateFacilityCommand>
{
    public UpdateFacilityCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.AreaId).NotEmpty();
        RuleFor(x => x.ArName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.EnName).NotEmpty().MaximumLength(200);
        RuleFor(x=>x.typeId).NotEmpty();
    }
}

public class UpdateFacilityCommandHandler(
    IFacilityRepository facilities,
    IGeographyRepository geography,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateFacilityCommand, FacilityDto>
{
    public async Task<FacilityDto> Handle(UpdateFacilityCommand request, CancellationToken ct)
    {
        var entity = await facilities.GetByIdAsync(request.Id, ct)
                     ?? throw new NotFoundException(nameof(FacilityEntity), request.Id);

        // Areas are read-only OCHA geography and carry no active flag, so existence is the only check.
        var area = await geography.GetAreaByIdAsync(request.AreaId, ct)
                   ?? throw new NotFoundException(nameof(AreaEntity), request.AreaId);

        // the code and the facility category are not touched: the code is immutable because beneficiary
        // FullCodes are built from it, and the category is fixed at creation
        entity.Update(request.ArName, request.EnName, area.Id, request.typeId);
        await unitOfWork.SaveChangesAsync(ct);

        // The update changed the area/type ids, so reload with the related objects
        // instead of using the stale navigations of the tracked entity.
        return (await facilities.GetByIdWithDetailsAsync(entity.Id, ct)
                ?? throw new NotFoundException(nameof(FacilityEntity), entity.Id))
               .ToDto();
    }
}
