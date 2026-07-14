using Clinic.Shared.DTOs.Invoices;

namespace Clinic.Shared.Abstractions;

public interface IInvoiceService
{
    Task<List<InvoiceResponse>> GetAllAsync(CancellationToken ct = default);
    Task<InvoiceResponse> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Guid> CreateAsync(CreateInvoiceRequest request, CancellationToken ct = default);
    Task UpdateAsync(Guid id, UpdateInvoiceRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}