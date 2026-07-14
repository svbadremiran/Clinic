using Clinic.Shared.DTOs.ActivityGroups;
using Clinic.Shared.DTOs.Activities;

namespace Clinic.Shared.Abstractions;

public interface IActivityGroupService
{
    Task<List<ActivityGroupResponse>> GetAllAsync(CancellationToken ct = default);
    Task<ActivityGroupResponse> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Guid> CreateAsync(CreateActivityGroupRequest request, CancellationToken ct = default);
    Task UpdateAsync(Guid id, UpdateActivityGroupRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}

public interface IActivityService
{
    Task<List<ActivityResponse>> GetAllAsync(CancellationToken ct = default);
    Task<ActivityResponse> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Guid> CreateAsync(CreateActivityRequest request, CancellationToken ct = default);
    Task UpdateAsync(Guid id, UpdateActivityRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
    Task<List<ActivityResponse>> GetByGroupAsync(Guid groupId, CancellationToken ct = default);
}

