using Clinic.Sdk.Shared.Attributes;
using Clinic.Shared.Abstractions;
using Clinic.Shared.DTOs.Payments;
using Clinic.Shared.Routes;
using System.Net.Http.Json;

namespace Clinic.Client.Services;

[ScopedService]
public class PaymentClientService(HttpClient client) : IPaymentService
{
    public async Task<List<PaymentResponse>> GetAllAsync(CancellationToken ct = default)
        => (await client.GetFromJsonAsync<List<PaymentResponse>>(ApiUrls.Payments.GetList(), ct))!;

    public async Task<PaymentResponse> GetByIdAsync(Guid id, CancellationToken ct = default)
        => (await client.GetFromJsonAsync<PaymentResponse>(ApiUrls.Payments.Get(id), ct))!;

    public async Task<List<PaymentResponse>> GetByStaffAsync(Guid staffId, CancellationToken ct = default)
        => (await client.GetFromJsonAsync<List<PaymentResponse>>(ApiUrls.Payments.GetByStaff(staffId), ct))!;

    public async Task<Guid> CreateAsync(CreatePaymentRequest request, CancellationToken ct = default)
    {
        var response = await client.PostAsJsonAsync(ApiUrls.Payments.Create(), request, ct);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<Guid>(ct));
    }

    public async Task UpdateAsync(Guid id, UpdatePaymentRequest request, CancellationToken ct = default)
    {
        var response = await client.PutAsJsonAsync(ApiUrls.Payments.Update(id), request, ct);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var response = await client.DeleteAsync(ApiUrls.Payments.Delete(id), ct);
        response.EnsureSuccessStatusCode();
    }
}
