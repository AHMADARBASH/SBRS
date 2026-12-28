using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.MedicalServices.Commands;

public sealed record ActivateMedicalServiceCommand(Guid Id) : IRequest;

public sealed class ActivateMedicalServiceCommandValidator : AbstractValidator<ActivateMedicalServiceCommand>
{
    public ActivateMedicalServiceCommandValidator() => RuleFor(x => x.Id).NotEmpty();
}

public sealed class ActivateMedicalServiceCommandHandler(
    IMedicalServiceRepository services, IUnitOfWork unitOfWork)
    : IRequestHandler<ActivateMedicalServiceCommand>
{
    public async Task Handle(ActivateMedicalServiceCommand c, CancellationToken ct)
    {
        var service = await services.GetByIdTrackedAsync(c.Id, ct)
                      ?? throw new NotFoundException(nameof(MedicalServiceEntity), c.Id);

        if (service.IsActive)
            throw new ConflictException("The medical service is already active.");

        service.Activate();
        await unitOfWork.SaveChangesAsync(ct);
    }
}
