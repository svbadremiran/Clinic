using Clinic.Shared.DTOs.CashOperations;

namespace Clinic.Shared.Abstractions;

public interface ICashOperationService
{
    Task<List<CashOperationResponse>> GetAllAsync(CancellationToken ct = default);
    Task<CashOperationResponse> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Guid> CreateAsync(CreateCashOperationRequest request, CancellationToken ct = default);
    Task UpdateAsync(Guid id, UpdateCashOperationRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}