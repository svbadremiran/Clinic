using Clinic.Sdk.Shared.Attributes;
using Clinic.Shared.Abstractions;
using Clinic.Shared.DTOs.Invoices;
using Clinic.Shared.Routes;
using System.Net.Http.Json;

namespace Clinic.Client.Services;

[ScopedService]
public class InvoiceClientService(HttpClient client) : IInvoiceService
{
    public async Task<List<InvoiceResponse>> GetAllAsync(CancellationToken ct = default)
        => (await client.GetFromJsonAsync<List<InvoiceResponse>>(ApiUrls.Invoices.GetList(), ct))!;

    public async Task<InvoiceResponse> GetByIdAsync(Guid id, CancellationToken ct = default)
        => (await client.GetFromJsonAsync<InvoiceResponse>(ApiUrls.Invoices.Get(id), ct))!;

    public async Task<Guid> CreateAsync(CreateInvoiceRequest request, CancellationToken ct = default)
    {
        var response = await client.PostAsJsonAsync(ApiUrls.Invoices.Create(), request, ct);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<Guid>(ct));
    }

    public async Task UpdateAsync(Guid id, UpdateInvoiceRequest request, CancellationToken ct = default)
    {
        var response = await client.PutAsJsonAsync(ApiUrls.Invoices.Update(id), request, ct);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var response = await client.DeleteAsync(ApiUrls.Invoices.Delete(id), ct);
        response.EnsureSuccessStatusCode();
    }
}
