using Clinic.Domain.ActivityAggregate;
using Clinic.Domain.ActivityGroupAggregate;
using Clinic.Infrastructure.Repositories.Abstractions;
using Clinic.Infrastructure.Specifications.Activities;
using Clinic.Shared.Abstractions;
using Clinic.Shared.DTOs.Activities;
using Clinic.Sdk.Shared.Attributes;

namespace Clinic.Application.Services;

[ScopedService]
public class ActivityService : IActivityService
{
    private readonly IActivityRepository _repo;
    private readonly IActivityGroupRepository _groupRepo;

    public ActivityService(IActivityRepository repo, IActivityGroupRepository groupRepo)
    {
        _repo = repo;
        _groupRepo = groupRepo;
    }

    public async Task<List<ActivityResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var items = await _repo.ListAsync(ct: ct);
        var result = new List<ActivityResponse>();
        foreach (var x in items)
        {
            var groupSpec = new ActivityGroupByIdSpecification(x.GroupId);
            var group = await _groupRepo.FirstOrDefaultAsync(groupSpec, ct);
            result.Add(new ActivityResponse(x.Id.Value, x.Name, x.GroupId.Value, group?.Name ?? "", x.FreePrice, x.HasMaterialCost, x.Abbreviation));
        }
        return result;
    }

    public async Task<ActivityResponse> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var spec = new ActivityByIdSpecification(new ActivityId(id));
        var item = await _repo.FirstOrDefaultAsync(spec, ct)
            ?? throw new Clinic.Sdk.Server.Shared.Exceptions.NotFoundException("Activity not found");
        var groupSpec = new ActivityGroupByIdSpecification(item.GroupId);
        var group = await _groupRepo.FirstOrDefaultAsync(groupSpec, ct);
        return new ActivityResponse(item.Id.Value, item.Name, item.GroupId.Value, group?.Name ?? "", item.FreePrice, item.HasMaterialCost, item.Abbreviation);
    }

    public async Task<List<ActivityResponse>> GetByGroupAsync(Guid groupId, CancellationToken ct = default)
    {
        var spec = new ActivitiesByGroupSpecification(new ActivityGroupId(groupId));
        var items = await _repo.ListAsync(spec, ct);
        var groupSpec = new ActivityGroupByIdSpecification(new ActivityGroupId(groupId));
        var group = await _groupRepo.FirstOrDefaultAsync(groupSpec, ct);
        return items.Select(x => new ActivityResponse(x.Id.Value, x.Name, x.GroupId.Value, group?.Name ?? "", x.FreePrice, x.HasMaterialCost, x.Abbreviation)).ToList();
    }

    public async Task<Guid> CreateAsync(CreateActivityRequest request, CancellationToken ct = default)
    {
        var groupId = new ActivityGroupId(request.GroupId);
        var entity = Activity.Create(request.Name, groupId, request.FreePrice, request.HasMaterialCost, request.Abbreviation);
        await _repo.AddAsync(entity, ct);
        return entity.Id.Value;
    }

    public async Task UpdateAsync(Guid id, UpdateActivityRequest request, CancellationToken ct = default)
    {
        var spec = new ActivityByIdSpecification(new ActivityId(id));
        var entity = await _repo.FirstOrDefaultAsync(spec, ct)
            ?? throw new Clinic.Sdk.Server.Shared.Exceptions.NotFoundException("Activity not found");
        var groupId = new ActivityGroupId(request.GroupId);
        entity.Update(request.Name, groupId, request.FreePrice, request.HasMaterialCost, request.Abbreviation);
        await _repo.UpdateAsync(entity, ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var spec = new ActivityByIdSpecification(new ActivityId(id));
        var entity = await _repo.FirstOrDefaultAsync(spec, ct)
            ?? throw new Clinic.Sdk.Server.Shared.Exceptions.NotFoundException("Activity not found");
        await _repo.DeleteAsync(entity, ct);
    }
}