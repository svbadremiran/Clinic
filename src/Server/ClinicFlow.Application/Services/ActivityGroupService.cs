using Clinic.Domain.ActivityGroupAggregate;
using Clinic.Infrastructure.Repositories.Abstractions;
using Clinic.Infrastructure.Specifications.ActivityGroups;
using Clinic.Shared.Abstractions;
using Clinic.Shared.DTOs.ActivityGroups;
using Clinic.Sdk.Shared.Attributes;

namespace Clinic.Application.Services;

[ScopedService]
public class ActivityGroupService : IActivityGroupService
{
    private readonly IActivityGroupRepository _repo;

    public ActivityGroupService(IActivityGroupRepository repo) => _repo = repo;

    public async Task<List<ActivityGroupResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var items = await _repo.ListAsync(ct: ct);
        return items.Select(x => new ActivityGroupResponse(x.Id.Value, x.Name)).ToList();
    }

    public async Task<ActivityGroupResponse> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var spec = new ActivityGroupByIdSpecification(new ActivityGroupId(id));
        var item = await _repo.FirstOrDefaultAsync(spec, ct)
            ?? throw new Clinic.Sdk.Server.Shared.Exceptions.NotFoundException("ActivityGroup not found");
        return new ActivityGroupResponse(item.Id.Value, item.Name);
    }

    public async Task<Guid> CreateAsync(CreateActivityGroupRequest request, CancellationToken ct = default)
    {
        var entity = ActivityGroup.Create(request.Name);
        await _repo.AddAsync(entity, ct);
        return entity.Id.Value;
    }

    public async Task UpdateAsync(Guid id, UpdateActivityGroupRequest request, CancellationToken ct = default)
    {
        var spec = new ActivityGroupByIdSpecification(new ActivityGroupId(id));
        var entity = await _repo.FirstOrDefaultAsync(spec, ct)
            ?? throw new Clinic.Sdk.Server.Shared.Exceptions.NotFoundException("ActivityGroup not found");
        entity.UpdateName(request.Name);
        await _repo.UpdateAsync(entity, ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var spec = new ActivityGroupByIdSpecification(new ActivityGroupId(id));
        var entity = await _repo.FirstOrDefaultAsync(spec, ct)
            ?? throw new Clinic.Sdk.Server.Shared.Exceptions.NotFoundException("ActivityGroup not found");
        await _repo.DeleteAsync(entity, ct);
    }
}