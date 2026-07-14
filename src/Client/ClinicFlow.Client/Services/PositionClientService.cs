using Clinic.Sdk.Shared.Attributes;
using Clinic.Shared.Abstractions;
using Clinic.Shared.DTOs.Positions;
using Clinic.Shared.Routes;
using System.Net.Http.Json;

namespace Clinic.Client.Services;

[ScopedService]
public class PositionClientService(HttpClient client) : IPositionService
{
    public async Task<List<PositionResponse>> GetAllAsync(CancellationToken ct = default)
        => (await client.GetFromJsonAsync<List<PositionResponse>>(ApiUrls.Positions.GetList(), ct))!;

    public async Task<PositionResponse> GetByIdAsync(Guid id, CancellationToken ct = default)
        => (await client.GetFromJsonAsync<PositionResponse>(ApiUrls.Positions.Get(id), ct))!;

    public async Task<Guid> CreateAsync(CreatePositionRequest request, CancellationToken ct = default)
    {
        var response = await client.PostAsJsonAsync(ApiUrls.Positions.Create(), request, ct);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<Guid>(ct));
    }

    public async Task UpdateAsync(Guid id, UpdatePositionRequest request, CancellationToken ct = default)
    {
        var response = await client.PutAsJsonAsync(ApiUrls.Positions.Update(id), request, ct);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var response = await client.DeleteAsync(ApiUrls.Positions.Delete(id), ct);
        response.EnsureSuccessStatusCode();
    }
}
