using Clinic.Domain.PositionRateAggregate;
using Clinic.Infrastructure.Repositories.Abstractions;
using Clinic.Infrastructure.Specifications.PositionRates;
using Clinic.Shared.Abstractions;
using Clinic.Shared.DTOs.PositionRates;
using Clinic.Sdk.Shared.Attributes;

namespace Clinic.Application.Services;

[ScopedService]
public class PositionRateService : IPositionRateService
{
    private readonly IPositionRateRepository _repo;

    public PositionRateService(IPositionRateRepository repo) => _repo = repo;

    public async Task<PositionRateResponse?> GetAsync(Guid workId, Guid sematId, Guid shiftId, CancellationToken ct = default)
    {
        var spec = new PositionRateByIdSpecification(new ActivityId(workId), new PositionId(sematId), new ShiftId(shiftId));
        var item = await _repo.FirstOrDefaultAsync(spec, ct);
        if (item == null) return null;
        return new PositionRateResponse(item.WorkId.Value, item.SematId.Value, item.ShiftId.Value, item.Percentage, item.ReferralCondition, item.FixedAmount);
    }

    public async Task<Guid> CreateAsync(CreatePositionRateRequest request, CancellationToken ct = default)
    {
        var entity = PositionRate.Create(new ActivityId(request.WorkId), new PositionId(request.SematId), new ShiftId(request.ShiftId), request.Percentage, request.ReferralCondition, request.FixedAmount);
        await _repo.AddAsync(entity, ct);
        return entity.Id.Value;
    }

    public async Task UpdateAsync(Guid workId, Guid sematId, Guid shiftId, UpdatePositionRateRequest request, CancellationToken ct = default)
    {
        var spec = new PositionRateByIdSpecification(new ActivityId(workId), new PositionId(sematId), new ShiftId(shiftId));
        var entity = await _repo.FirstOrDefaultAsync(spec, ct)
            ?? throw new Clinic.Sdk.Server.Shared.Exceptions.NotFoundException("PositionRate not found");
        entity.Update(request.Percentage, request.ReferralCondition, request.FixedAmount);
        await _repo.UpdateAsync(entity, ct);
    }

    public async Task DeleteAsync(Guid workId, Guid sematId, Guid shiftId, CancellationToken ct = default)
    {
        var spec = new PositionRateByIdSpecification(new ActivityId(workId), new PositionId(sematId), new ShiftId(shiftId));
        var entity = await _repo.FirstOrDefaultAsync(spec, ct)
            ?? throw new Clinic.Sdk.Server.Shared.Exceptions.NotFoundException("PositionRate not found");
        await _repo.DeleteAsync(entity, ct);
    }
}