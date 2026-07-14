using Clinic.Sdk.Shared.Attributes;
using Clinic.Shared.Abstractions;
using Clinic.Shared.DTOs.Staff;
using Clinic.Shared.Routes;
using System.Net.Http.Json;

namespace Clinic.Client.Services;

[ScopedService]
public class StaffClientService(HttpClient client) : IStaffService
{
    public async Task<List<StaffResponse>> GetAllAsync(CancellationToken ct = default)
        => (await client.GetFromJsonAsync<List<StaffResponse>>(ApiUrls.StaffMembers.GetList(), ct))!;

    public async Task<StaffResponse> GetByIdAsync(Guid id, CancellationToken ct = default)
        => (await client.GetFromJsonAsync<StaffResponse>(ApiUrls.StaffMembers.Get(id), ct))!;

    public async Task<Guid> CreateAsync(CreateStaffRequest request, CancellationToken ct = default)
    {
        var response = await client.PostAsJsonAsync(ApiUrls.StaffMembers.Create(), request, ct);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<Guid>(ct));
    }

    public async Task UpdateAsync(Guid id, UpdateStaffRequest request, CancellationToken ct = default)
    {
        var response = await client.PutAsJsonAsync(ApiUrls.StaffMembers.Update(id), request, ct);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var response = await client.DeleteAsync(ApiUrls.StaffMembers.Delete(id), ct);
        response.EnsureSuccessStatusCode();
    }
}
