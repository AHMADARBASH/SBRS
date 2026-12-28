using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.MedicalServices.Commands;

public sealed record DeleteMedicalServiceCommand(Guid Id) : IRequest;

public sealed class DeleteMedicalServiceCommandValidator : AbstractValidator<DeleteMedicalServiceCommand>
{
    public DeleteMedicalServiceCommandValidator() => RuleFor(x => x.Id).NotEmpty();
}

public sealed class DeleteMedicalServiceCommandHandler(
    IMedicalServiceRepository services, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteMedicalServiceCommand>
{
    public async Task Handle(DeleteMedicalServiceCommand c, CancellationToken ct)
    {
        var service = await services.GetByIdTrackedAsync(c.Id, ct)
                      ?? throw new NotFoundException(nameof(MedicalServiceEntity), c.Id);

        if (!service.IsActive)
            throw new ConflictException("The medical service is already deactivated.");

        service.Deactivate();
        await unitOfWork.SaveChangesAsync(ct);
    }
}
