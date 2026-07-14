using Clinic.Sdk.Shared.Attributes;
using Clinic.Shared.Abstractions;
using Clinic.Shared.DTOs.ActivityGroups;
using Clinic.Shared.Routes;
using System.Net.Http.Json;

namespace Clinic.Client.Services;

[ScopedService]
public class ActivityGroupClientService(HttpClient client) : IActivityGroupService
{
    public async Task<List<ActivityGroupResponse>> GetAllAsync(CancellationToken ct = default)
        => (await client.GetFromJsonAsync<List<ActivityGroupResponse>>(ApiUrls.ActivityGroups.GetList(), ct))!;

    public async Task<ActivityGroupResponse> GetByIdAsync(Guid id, CancellationToken ct = default)
        => (await client.GetFromJsonAsync<ActivityGroupResponse>(ApiUrls.ActivityGroups.Get(id), ct))!;

    public async Task<Guid> CreateAsync(CreateActivityGroupRequest request, CancellationToken ct = default)
    {
        var response = await client.PostAsJsonAsync(ApiUrls.ActivityGroups.Create(), request, ct);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<Guid>(ct));
    }

    public async Task UpdateAsync(Guid id, UpdateActivityGroupRequest request, CancellationToken ct = default)
    {
        var response = await client.PutAsJsonAsync(ApiUrls.ActivityGroups.Update(id), request, ct);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var response = await client.DeleteAsync(ApiUrls.ActivityGroups.Delete(id), ct);
        response.EnsureSuccessStatusCode();
    }
}
