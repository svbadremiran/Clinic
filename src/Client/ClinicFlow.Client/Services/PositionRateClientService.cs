using Clinic.Sdk.Shared.Attributes;
using Clinic.Shared.Abstractions;
using Clinic.Shared.DTOs.PositionRates;
using Clinic.Shared.Routes;
using System.Net.Http.Json;

namespace Clinic.Client.Services;

[ScopedService]
public class PositionRateClientService(HttpClient client) : IPositionRateService
{
    public async Task<PositionRateResponse> GetAsync(Guid workId, Guid sematId, Guid shiftId, CancellationToken ct = default)
        => (await client.GetFromJsonAsync<PositionRateResponse>(ApiUrls.PositionRates.Get(workId, sematId, shiftId), ct))!;

    public async Task<Guid> CreateAsync(CreatePositionRateRequest request, CancellationToken ct = default)
    {
        var response = await client.PostAsJsonAsync(ApiUrls.PositionRates.Create(), request, ct);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<Guid>(ct));
    }

    public async Task UpdateAsync(Guid workId, Guid sematId, Guid shiftId, UpdatePositionRateRequest request, CancellationToken ct = default)
    {
        var response = await client.PutAsJsonAsync(ApiUrls.PositionRates.Update(workId, sematId, shiftId), request, ct);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(Guid workId, Guid sematId, Guid shiftId, CancellationToken ct = default)
    {
        var response = await client.DeleteAsync(ApiUrls.PositionRates.Delete(workId, sematId, shiftId), ct);
        response.EnsureSuccessStatusCode();
    }
}
