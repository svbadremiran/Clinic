using Clinic.Shared.DTOs.Payments;

namespace Clinic.Shared.Abstractions;

public interface IPaymentService
{
    Task<List<PaymentResponse>> GetAllAsync(CancellationToken ct = default);
    Task<PaymentResponse> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<List<PaymentResponse>> GetByStaffAsync(Guid staffId, CancellationToken ct = default);
    Task<Guid> CreateAsync(CreatePaymentRequest request, CancellationToken ct = default);
    Task UpdateAsync(Guid id, UpdatePaymentRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}