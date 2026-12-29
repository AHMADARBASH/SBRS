using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.XRays.DTOs;
using SBRS.Application.Features.XRays.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.XRays.Commands;

public sealed record UpdateXRayCommand(Guid Id, string ArName, string EnName, string Code)
    : IRequest<XRayDto>;

public sealed class UpdateXRayCommandValidator : AbstractValidator<UpdateXRayCommand>
{
    public UpdateXRayCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.ArName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.EnName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
    }
}

public sealed class UpdateXRayCommandHandler(IXRayRepository xRays, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateXRayCommand, XRayDto>
{
    public async Task<XRayDto> Handle(UpdateXRayCommand c, CancellationToken ct)
    {
        var entity = await xRays.GetByIdAsync(c.Id, ct)
                     ?? throw new NotFoundException(nameof(XRayEntity), c.Id);

        var code = c.Code.Trim();
        if (await xRays.CodeExistsAsync(code, c.Id, ct))
            throw new ConflictException($"X-ray code '{code}' already exists.");

        entity.Update(c.ArName, c.EnName, code);
        await unitOfWork.SaveChangesAsync(ct);

        return entity.ToDto();
    }
}
