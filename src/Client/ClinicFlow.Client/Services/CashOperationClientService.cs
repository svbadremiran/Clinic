using Clinic.Sdk.Shared.Attributes;
using Clinic.Shared.Abstractions;
using Clinic.Shared.DTOs.CashOperations;
using Clinic.Shared.Routes;
using System.Net.Http.Json;

namespace Clinic.Client.Services;

[ScopedService]
public class CashOperationClientService(HttpClient client) : ICashOperationService
{
    public async Task<List<CashOperationResponse>> GetAllAsync(CancellationToken ct = default)
        => (await client.GetFromJsonAsync<List<CashOperationResponse>>(ApiUrls.CashOperations.GetList(), ct))!;

    public async Task<CashOperationResponse> GetByIdAsync(Guid id, CancellationToken ct = default)
        => (await client.GetFromJsonAsync<CashOperationResponse>(ApiUrls.CashOperations.Get(id), ct))!;

    public async Task<Guid> CreateAsync(CreateCashOperationRequest request, CancellationToken ct = default)
    {
        var response = await client.PostAsJsonAsync(ApiUrls.CashOperations.Create(), request, ct);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<Guid>(ct));
    }

    public async Task UpdateAsync(Guid id, UpdateCashOperationRequest request, CancellationToken ct = default)
    {
        var response = await client.PutAsJsonAsync(ApiUrls.CashOperations.Update(id), request, ct);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var response = await client.DeleteAsync(ApiUrls.CashOperations.Delete(id), ct);
        response.EnsureSuccessStatusCode();
    }
}
