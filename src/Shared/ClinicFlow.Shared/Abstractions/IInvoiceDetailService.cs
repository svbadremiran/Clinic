using Clinic.Shared.DTOs.InvoiceDetails;

namespace Clinic.Shared.Abstractions;

public interface IInvoiceDetailService
{
    Task<List<InvoiceDetailResponse>> GetByInvoiceAsync(Guid invoiceId, CancellationToken ct = default);
    Task<Guid> CreateAsync(CreateInvoiceDetailRequest request, CancellationToken ct = default);
    Task UpdateAsync(Guid id, UpdateInvoiceDetailRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}