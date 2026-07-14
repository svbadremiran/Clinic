using Clinic.Sdk.Shared.Attributes;
using Clinic.Shared.Abstractions;
using Clinic.Shared.DTOs.InvoiceDetails;
using Clinic.Shared.Routes;
using System.Net.Http.Json;

namespace Clinic.Client.Services;

[ScopedService]
public class InvoiceDetailClientService(HttpClient client) : IInvoiceDetailService
{
    public async Task<List<InvoiceDetailResponse>> GetByInvoiceAsync(Guid invoiceId, CancellationToken ct = default)
        => (await client.GetFromJsonAsync<List<InvoiceDetailResponse>>(ApiUrls.InvoiceDetails.GetByInvoice(invoiceId), ct))!;

    public async Task<Guid> CreateAsync(CreateInvoiceDetailRequest request, CancellationToken ct = default)
    {
        var response = await client.PostAsJsonAsync(ApiUrls.InvoiceDetails.Create(), request, ct);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<Guid>(ct));
    }

    public async Task UpdateAsync(Guid id, UpdateInvoiceDetailRequest request, CancellationToken ct = default)
    {
        var response = await client.PutAsJsonAsync(ApiUrls.InvoiceDetails.Update(id), request, ct);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var response = await client.DeleteAsync(ApiUrls.InvoiceDetails.Delete(id), ct);
        response.EnsureSuccessStatusCode();
    }
}
