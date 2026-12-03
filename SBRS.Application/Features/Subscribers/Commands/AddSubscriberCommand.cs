using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.Subscribers.DTOs;
using SBRS.Application.Features.Visits;
using SBRS.Domain.Entities;
using SBRS.Domain.Exceptions;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Subscribers.Commands;

public sealed record AddSubscriberCommand(
    Guid FacilityId,
    Guid BeneficiaryId,
    Guid ActivityLogId) : IRequest<SubscriberDto>;

public sealed class AddSubscriberCommandValidator : AbstractValidator<AddSubscriberCommand>
{
    public AddSubscriberCommandValidator()
    {
        RuleFor(x => x.FacilityId).NotEmpty();
        RuleFor(x => x.BeneficiaryId).NotEmpty();
        RuleFor(x => x.ActivityLogId).NotEmpty();
    }
}

public sealed class AddSubscriberCommandHandler(
    ISubscriberRepository subscribers,
    IActivityLogRepository activityLogs,
    IBeneficiaryRepository beneficiaries,
    IFacilityBeneficiaryRepository enrollments,
    IBeneficiaryIdentityRepository identities,
    IGeographyRepository geography,
    IUnitOfWork uow) : IRequestHandler<AddSubscriberCommand, SubscriberDto>
{
    public async Task<SubscriberDto> Handle(AddSubscriberCommand c, CancellationToken ct)
    {
        var activityLog = await activityLogs.GetByIdAsync(c.ActivityLogId, c.FacilityId, ct)
                          ?? throw new NotFoundException(nameof(ActivityLogEntity), c.ActivityLogId);

        if (!activityLog.IsActive)
            throw new DomainException("The activity log is inactive.");

        if (activityLog.IsCompleted)
            throw new DomainException("The activity log is completed.");

        // same eligibility rule as visits: exists, active, not merged away, enrolled at the facility
        await VisitRules.GetEligibleBeneficiaryAsync(
            c.BeneficiaryId, c.FacilityId, beneficiaries, enrollments, ct);

        if (await subscribers.ExistsAsync(c.BeneficiaryId, c.ActivityLogId, ct))
            throw new ConflictException("The beneficiary is already subscribed to this activity log.");

        var entity = new SubscriberEntity(c.BeneficiaryId, c.ActivityLogId);
        await subscribers.AddAsync(entity, ct);
        await uow.SaveChangesAsync(ct);

        var created = await subscribers.GetByIdAsync(entity.Id, c.FacilityId, ct)
                      ?? throw new NotFoundException(nameof(SubscriberEntity), entity.Id);

        var dtos = await SubscriberDtoBuilder.BuildAsync([created], identities, geography, ct);
        return dtos[0];
    }
}
