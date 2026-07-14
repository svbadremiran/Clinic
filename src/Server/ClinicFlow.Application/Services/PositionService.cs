using Clinic.Domain.PositionAggregate;
using Clinic.Infrastructure.Repositories.Abstractions;
using Clinic.Infrastructure.Specifications.Positions;
using Clinic.Shared.Abstractions;
using Clinic.Shared.DTOs.Positions;
using Clinic.Sdk.Shared.Attributes;

namespace Clinic.Application.Services;

[ScopedService]
public class PositionService : IPositionService
{
    private readonly IPositionRepository _repo;

    public PositionService(IPositionRepository repo) => _repo = repo;

    public async Task<List<PositionResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var spec = new PositionsDefaultSpecification();
        var items = await _repo.ListAsync(spec, ct);
        return items.Select(x => new PositionResponse(x.Id.Value, x.Name)).ToList();
    }

    public async Task<PositionResponse> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var spec = new PositionByIdSpecification(new PositionId(id));
        var item = await _repo.FirstOrDefaultAsync(spec, ct)
            ?? throw new Clinic.Sdk.Server.Shared.Exceptions.NotFoundException("Position not found");
        return new PositionResponse(item.Id.Value, item.Name);
    }

    public async Task<Guid> CreateAsync(CreatePositionRequest request, CancellationToken ct = default)
    {
        var entity = Position.Create(request.Name);
        await _repo.AddAsync(entity, ct);
        return entity.Id.Value;
    }

    public async Task UpdateAsync(Guid id, UpdatePositionRequest request, CancellationToken ct = default)
    {
        var spec = new PositionByIdSpecification(new PositionId(id));
        var entity = await _repo.FirstOrDefaultAsync(spec, ct)
            ?? throw new Clinic.Sdk.Server.Shared.Exceptions.NotFoundException("Position not found");
        entity.UpdateName(request.Name);
        await _repo.UpdateAsync(entity, ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var spec = new PositionByIdSpecification(new PositionId(id));
        var entity = await _repo.FirstOrDefaultAsync(spec, ct)
            ?? throw new Clinic.Sdk.Server.Shared.Exceptions.NotFoundException("Position not found");
        await _repo.DeleteAsync(entity, ct);
    }
}
