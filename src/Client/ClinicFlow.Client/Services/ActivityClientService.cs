using Clinic.Sdk.Shared.Attributes;
using Clinic.Shared.Abstractions;
using Clinic.Shared.DTOs.Activities;
using Clinic.Shared.Routes;
using System.Net.Http.Json;

namespace Clinic.Client.Services;

[ScopedService]
public class ActivityClientService(HttpClient client) : IActivityService
{
    public async Task<List<ActivityResponse>> GetAllAsync(CancellationToken ct = default)
        => (await client.GetFromJsonAsync<List<ActivityResponse>>(ApiUrls.Activities.GetList(), ct))!;

    public async Task<ActivityResponse> GetByIdAsync(Guid id, CancellationToken ct = default)
        => (await client.GetFromJsonAsync<ActivityResponse>(ApiUrls.Activities.Get(id), ct))!;

    public async Task<Guid> CreateAsync(CreateActivityRequest request, CancellationToken ct = default)
    {
        var response = await client.PostAsJsonAsync(ApiUrls.Activities.Create(), request, ct);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<Guid>(ct));
    }

    public async Task UpdateAsync(Guid id, UpdateActivityRequest request, CancellationToken ct = default)
    {
        var response = await client.PutAsJsonAsync(ApiUrls.Activities.Update(id), request, ct);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var response = await client.DeleteAsync(ApiUrls.Activities.Delete(id), ct);
        response.EnsureSuccessStatusCode();
    }
}
