using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.Groups.DTOs;
using SBRS.Application.Features.Groups.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Groups.Commands;

public sealed record AddGroupMembersCommand(
    Guid GroupId, Guid FacilityId, IReadOnlyList<Guid> BeneficiaryIds)
    : IRequest<IReadOnlyList<BeneficiaryGroupDto>>;

public sealed class AddGroupMembersCommandValidator : AbstractValidator<AddGroupMembersCommand>
{
    public AddGroupMembersCommandValidator()
    {
        RuleFor(x => x.GroupId).NotEmpty();
        RuleFor(x => x.FacilityId).NotEmpty();

        RuleFor(x => x.BeneficiaryIds)
            .NotNull()
            .Must(ids => ids is not null && ids.Count is >= 1 and <= 100)
            .WithMessage("Provide between 1 and 100 beneficiary ids.")
            .Must(ids => ids is null || ids.Distinct().Count() == ids.Count)
            .WithMessage("The same beneficiary cannot appear more than once.");

        RuleForEach(x => x.BeneficiaryIds).NotEmpty();
    }
}

public sealed class AddGroupMembersCommandHandler(
    IGroupRepository groups,
    IBeneficiaryGroupRepository memberships,
    IBeneficiaryRepository beneficiaries,
    IFacilityBeneficiaryRepository enrollments,
    IBeneficiaryIdentityRepository identities,
    IGeographyRepository geography,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AddGroupMembersCommand, IReadOnlyList<BeneficiaryGroupDto>>
{
    public async Task<IReadOnlyList<BeneficiaryGroupDto>> Handle(
        AddGroupMembersCommand c, CancellationToken ct)
    {
        var group = await groups.GetByIdWithDetailsAsync(c.GroupId, c.FacilityId, ct)
                    ?? throw new NotFoundException(nameof(GroupEntity), c.GroupId);

        var ids = c.BeneficiaryIds.Distinct().ToList();

        // Enrollment table drives facility membership; RegistrationFacilityId is never used.
        var enrolledIds = await enrollments.GetEnrolledBeneficiaryIdsAsync(ids, c.FacilityId, ct);
        var activeUnmergedIds = await beneficiaries.GetActiveUnmergedBeneficiaryIdsAsync(ids, ct);

        foreach (var id in ids)
            if (!enrolledIds.Contains(id) || !activeUnmergedIds.Contains(id))
                throw new NotFoundException(nameof(BeneficiaryEntity), id);

        // One group per facility: never move a beneficiary who is already grouped here.
        var alreadyGrouped = await memberships.GetExistingBeneficiaryIdsAsync(c.FacilityId, ids, ct);
        if (alreadyGrouped.Count > 0)
            throw new ConflictException(
                $"Beneficiary {alreadyGrouped.First()} already belongs to a group in this facility.");

        // All-or-nothing: every membership is committed in one SaveChangesAsync,
        // with the database unique index as the final guard against races.
        var entities = ids.Select(id => new BeneficiaryGroupEntity(id, group)).ToList();
        await memberships.AddRangeAsync(entities, ct);
        await unitOfWork.SaveChangesAsync(ct);

        var created = await memberships.GetByIdsWithBeneficiaryAsync(
            entities.Select(e => e.Id).ToList(), ct);
        var createdMap = created.ToDictionary(m => m.Id);

        var createdBeneficiaries = created.Select(m => m.Beneficiary).ToList();
        var identityMap = await identities.GetByBeneficiaryIdsAsync(
            createdBeneficiaries.Select(b => b.Id).ToList(), ct);
        var areaMap = await geography.GetAreaChainsAsync(
            createdBeneficiaries.Select(b => b.AreaId).ToList(), ct);
        var counts = await groups.GetMemberCountsAsync([group.Id], ct);
        var groupDto = group.ToDto(counts.GetValueOrDefault(group.Id));

        return entities.Select(e =>
        {
            var m = createdMap[e.Id];
            var b = m.Beneficiary;
            return m.ToDto(groupDto,
                identityMap.TryGetValue(b.Id, out var list) ? list : [],
                areaMap.TryGetValue(b.AreaId, out var area) ? area : null);
        }).ToList();
    }
}
