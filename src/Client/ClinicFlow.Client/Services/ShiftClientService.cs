using Clinic.Sdk.Shared.Attributes;
using Clinic.Shared.Abstractions;
using Clinic.Shared.DTOs.Shifts;
using Clinic.Shared.Routes;
using System.Net.Http.Json;

namespace Clinic.Client.Services;

[ScopedService]
public class ShiftClientService(HttpClient client) : IShiftService
{
    public async Task<List<ShiftResponse>> GetAllAsync(CancellationToken ct = default)
        => (await client.GetFromJsonAsync<List<ShiftResponse>>(ApiUrls.Shifts.GetList(), ct))!;

    public async Task<ShiftResponse> GetByIdAsync(Guid id, CancellationToken ct = default)
        => (await client.GetFromJsonAsync<ShiftResponse>(ApiUrls.Shifts.Get(id), ct))!;

    public async Task<Guid> CreateAsync(CreateShiftRequest request, CancellationToken ct = default)
    {
        var response = await client.PostAsJsonAsync(ApiUrls.Shifts.Create(), request, ct);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<Guid>(ct));
    }

    public async Task UpdateAsync(Guid id, UpdateShiftRequest request, CancellationToken ct = default)
    {
        var response = await client.PutAsJsonAsync(ApiUrls.Shifts.Update(id), request, ct);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var response = await client.DeleteAsync(ApiUrls.Shifts.Delete(id), ct);
        response.EnsureSuccessStatusCode();
    }
}
