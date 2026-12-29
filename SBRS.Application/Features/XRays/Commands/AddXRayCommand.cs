using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.XRays.DTOs;
using SBRS.Application.Features.XRays.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.XRays.Commands;

public sealed record AddXRayCommand(string ArName, string EnName, string Code)
    : IRequest<XRayDto>;

public sealed class AddXRayCommandValidator : AbstractValidator<AddXRayCommand>
{
    public AddXRayCommandValidator()
    {
        RuleFor(x => x.ArName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.EnName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
    }
}

public sealed class AddXRayCommandHandler(IXRayRepository xRays, IUnitOfWork unitOfWork)
    : IRequestHandler<AddXRayCommand, XRayDto>
{
    public async Task<XRayDto> Handle(AddXRayCommand c, CancellationToken ct)
    {
        var code = c.Code.Trim();
        if (await xRays.CodeExistsAsync(code, null, ct))
            throw new ConflictException($"X-ray code '{code}' already exists.");

        var entity = new XRayEntity(c.ArName, c.EnName, code);
        await xRays.AddAsync(entity, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return entity.ToDto();
    }
}
