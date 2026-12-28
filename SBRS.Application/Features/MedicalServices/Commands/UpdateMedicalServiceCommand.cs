using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.MedicalServices.DTOs;
using SBRS.Application.Features.MedicalServices.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.MedicalServices.Commands;

public sealed record UpdateMedicalServiceCommand(
    Guid Id, string ArName, string EnName, string Code, Guid CategoryId) : IRequest<MedicalServiceDto>;

public sealed class UpdateMedicalServiceCommandValidator : AbstractValidator<UpdateMedicalServiceCommand>
{
    public UpdateMedicalServiceCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.ArName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.EnName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
        RuleFor(x => x.CategoryId).NotEmpty();
    }
}

public sealed class UpdateMedicalServiceCommandHandler(
    IMedicalServiceRepository services,
    IMedicalServiceCategoryRepository categories,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateMedicalServiceCommand, MedicalServiceDto>
{
    public async Task<MedicalServiceDto> Handle(UpdateMedicalServiceCommand c, CancellationToken ct)
    {
        var service = await services.GetByIdTrackedAsync(c.Id, ct)
                      ?? throw new NotFoundException(nameof(MedicalServiceEntity), c.Id);

        var category = await categories.GetByIdAsync(c.CategoryId, ct)
                       ?? throw new NotFoundException(nameof(MedicalServiceCategoryEntity), c.CategoryId);

        var code = c.Code.Trim();
        if (await services.CodeExistsAsync(code, c.Id, ct))
            throw new ConflictException($"Medical service code '{code}' already exists.");

        service.Update(c.ArName, c.EnName, code, category.Id);
        await unitOfWork.SaveChangesAsync(ct);

        return service.ToDto(category);
    }
}
