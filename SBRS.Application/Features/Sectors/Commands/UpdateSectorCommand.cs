using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.Sectors.DTOs;
using SBRS.Application.Features.Sectors.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Exceptions;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Sectors.Commands;

public sealed record UpdateSectorCommand(
    Guid Id, string ArName, string EnName, string Code, Guid FacilityCategoryId, bool IsActive)
    : IRequest<SectorDto>;

public sealed class UpdateSectorCommandValidator : AbstractValidator<UpdateSectorCommand>
{
    public UpdateSectorCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.ArName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.EnName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
        RuleFor(x => x.FacilityCategoryId).NotEmpty();
    }
}

public sealed class UpdateSectorCommandHandler(ISectorRepository sectors, IUnitOfWork uow)
    : IRequestHandler<UpdateSectorCommand, SectorDto>
{
    public async Task<SectorDto> Handle(UpdateSectorCommand c, CancellationToken ct)
    {
        var sector = await sectors.GetByIdTrackedAsync(c.Id, ct)
                     ?? throw new NotFoundException(nameof(SectorEntity), c.Id);

        if (!await sectors.FacilityCategoryExistsAsync(c.FacilityCategoryId, ct))
            throw new DomainException("The selected facility category does not exist.");

        if (c.FacilityCategoryId != sector.FacilityCategoryId &&
            await sectors.HasFacilitiesAsync(sector.Id, ct))
            throw new DomainException(
                "The facility category of a sector that has facilities cannot be changed.");

        var code = c.Code.Trim();
        if (await sectors.CodeExistsAsync(code, c.Id, ct))
            throw new ConflictException($"Sector code '{code}' already exists.");

        sector.Update(c.FacilityCategoryId, c.ArName, c.EnName, code, c.IsActive);
        await uow.SaveChangesAsync(ct);

        var updated = await sectors.GetByIdAsync(sector.Id, ct)
                      ?? throw new NotFoundException(nameof(SectorEntity), sector.Id);

        return updated.ToDto();
    }
}
