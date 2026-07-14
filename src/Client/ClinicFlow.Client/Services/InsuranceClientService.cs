using Clinic.Sdk.Shared.Attributes;
using Clinic.Shared.Abstractions;
using Clinic.Shared.DTOs.Insurances;
using Clinic.Shared.Routes;
using System.Net.Http.Json;

namespace Clinic.Client.Services;

[ScopedService]
public class InsuranceClientService(HttpClient client) : IInsuranceService
{
    public async Task<List<InsuranceResponse>> GetAllAsync(CancellationToken ct = default)
        => (await client.GetFromJsonAsync<List<InsuranceResponse>>(ApiUrls.Insurances.GetList(), ct))!;

    public async Task<InsuranceResponse> GetByIdAsync(Guid id, CancellationToken ct = default)
        => (await client.GetFromJsonAsync<InsuranceResponse>(ApiUrls.Insurances.Get(id), ct))!;

    public async Task<Guid> CreateAsync(CreateInsuranceRequest request, CancellationToken ct = default)
    {
        var response = await client.PostAsJsonAsync(ApiUrls.Insurances.Create(), request, ct);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<Guid>(ct));
    }

    public async Task UpdateAsync(Guid id, UpdateInsuranceRequest request, CancellationToken ct = default)
    {
        var response = await client.PutAsJsonAsync(ApiUrls.Insurances.Update(id), request, ct);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var response = await client.DeleteAsync(ApiUrls.Insurances.Delete(id), ct);
        response.EnsureSuccessStatusCode();
    }
}
