using Clinic.Shared.DTOs.PositionRates;

namespace Clinic.Shared.Abstractions;

public interface IPositionRateService
{
    Task<PositionRateResponse> GetAsync(Guid workId, Guid sematId, Guid shiftId, CancellationToken ct = default);
    Task<Guid> CreateAsync(CreatePositionRateRequest request, CancellationToken ct = default);
    Task UpdateAsync(Guid workId, Guid sematId, Guid shiftId, UpdatePositionRateRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid workId, Guid sematId, Guid shiftId, CancellationToken ct = default);
}