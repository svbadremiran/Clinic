using Clinic.Domain.ShiftAggregate;
using Clinic.Infrastructure.Repositories.Abstractions;
using Clinic.Infrastructure.Specifications.Shifts;
using Clinic.Shared.Abstractions;
using Clinic.Shared.DTOs.Shifts;
using Clinic.Sdk.Shared.Attributes;

namespace Clinic.Application.Services;

[ScopedService]
public class ShiftService : IShiftService
{
    private readonly IShiftRepository _repo;

    public ShiftService(IShiftRepository repo) => _repo = repo;

    public async Task<List<ShiftResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var spec = new ShiftsDefaultSpecification();
        var items = await _repo.ListAsync(spec, ct);
        return items.Select(x => new ShiftResponse(x.Id.Value, x.Name, x.Hours)).ToList();
    }

    public async Task<ShiftResponse> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var spec = new ShiftByIdSpecification(new ShiftId(id));
        var item = await _repo.FirstOrDefaultAsync(spec, ct)
            ?? throw new Clinic.Sdk.Server.Shared.Exceptions.NotFoundException("Shift not found");
        return new ShiftResponse(item.Id.Value, item.Name, item.Hours);
    }

    public async Task<Guid> CreateAsync(CreateShiftRequest request, CancellationToken ct = default)
    {
        var entity = Shift.Create(request.Name, request.Hours);
        await _repo.AddAsync(entity, ct);
        return entity.Id.Value;
    }

    public async Task UpdateAsync(Guid id, UpdateShiftRequest request, CancellationToken ct = default)
    {
        var spec = new ShiftByIdSpecification(new ShiftId(id));
        var entity = await _repo.FirstOrDefaultAsync(spec, ct)
            ?? throw new Clinic.Sdk.Server.Shared.Exceptions.NotFoundException("Shift not found");
        entity.Update(request.Name, request.Hours);
        await _repo.UpdateAsync(entity, ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var spec = new ShiftByIdSpecification(new ShiftId(id));
        var entity = await _repo.FirstOrDefaultAsync(spec, ct)
            ?? throw new Clinic.Sdk.Server.Shared.Exceptions.NotFoundException("Shift not found");
        await _repo.DeleteAsync(entity, ct);
    }
}
