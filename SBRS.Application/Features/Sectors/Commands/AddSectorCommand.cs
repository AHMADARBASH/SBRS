using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.Sectors.DTOs;
using SBRS.Application.Features.Sectors.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Exceptions;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Sectors.Commands;

public sealed record AddSectorCommand(string ArName, string EnName, string Code, Guid FacilityCategoryId)
    : IRequest<SectorDto>;

public sealed class AddSectorCommandValidator : AbstractValidator<AddSectorCommand>
{
    public AddSectorCommandValidator()
    {
        RuleFor(x => x.ArName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.EnName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
        RuleFor(x => x.FacilityCategoryId).NotEmpty();
    }
}

public sealed class AddSectorCommandHandler(ISectorRepository sectors, IUnitOfWork uow)
    : IRequestHandler<AddSectorCommand, SectorDto>
{
    public async Task<SectorDto> Handle(AddSectorCommand c, CancellationToken ct)
    {
        if (!await sectors.FacilityCategoryExistsAsync(c.FacilityCategoryId, ct))
            throw new DomainException("The selected facility category does not exist.");

        var code = c.Code.Trim();
        if (await sectors.CodeExistsAsync(code, null, ct))
            throw new ConflictException($"Sector code '{code}' already exists.");

        var sector = new SectorEntity(c.FacilityCategoryId, c.ArName, c.EnName, code);
        await sectors.AddAsync(sector, ct);
        await uow.SaveChangesAsync(ct);

        var created = await sectors.GetByIdAsync(sector.Id, ct)
                      ?? throw new NotFoundException(nameof(SectorEntity), sector.Id);

        return created.ToDto();
    }
}
