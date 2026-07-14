using Clinic.Domain.InsuranceAggregate;
using Clinic.Infrastructure.Repositories.Abstractions;
using Clinic.Infrastructure.Specifications.Insurances;
using Clinic.Shared.Abstractions;
using Clinic.Shared.DTOs.Insurances;
using Clinic.Sdk.Shared.Attributes;

namespace Clinic.Application.Services;

[ScopedService]
public class InsuranceService : IInsuranceService
{
    private readonly IInsuranceRepository _repo;

    public InsuranceService(IInsuranceRepository repo) => _repo = repo;

    public async Task<List<InsuranceResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var spec = new InsurancesDefaultSpecification();
        var items = await _repo.ListAsync(spec, ct);
        return items.Select(x => new InsuranceResponse(x.Id.Value, x.Name, x.TokenId, x.IsPrimary)).ToList();
    }

    public async Task<InsuranceResponse> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var spec = new InsuranceByIdSpecification(new InsuranceId(id));
        var item = await _repo.FirstOrDefaultAsync(spec, ct)
            ?? throw new Clinic.Sdk.Server.Shared.Exceptions.NotFoundException("Insurance not found");
        return new InsuranceResponse(item.Id.Value, item.Name, item.TokenId, item.IsPrimary);
    }

    public async Task<Guid> CreateAsync(CreateInsuranceRequest request, CancellationToken ct = default)
    {
        var entity = Insurance.Create(request.Name, request.TokenId, request.IsPrimary);
        await _repo.AddAsync(entity, ct);
        return entity.Id.Value;
    }

    public async Task UpdateAsync(Guid id, UpdateInsuranceRequest request, CancellationToken ct = default)
    {
        var spec = new InsuranceByIdSpecification(new InsuranceId(id));
        var entity = await _repo.FirstOrDefaultAsync(spec, ct)
            ?? throw new Clinic.Sdk.Server.Shared.Exceptions.NotFoundException("Insurance not found");
        entity.Update(request.Name, request.TokenId, request.IsPrimary);
        await _repo.UpdateAsync(entity, ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var spec = new InsuranceByIdSpecification(new InsuranceId(id));
        var entity = await _repo.FirstOrDefaultAsync(spec, ct)
            ?? throw new Clinic.Sdk.Server.Shared.Exceptions.NotFoundException("Insurance not found");
        await _repo.DeleteAsync(entity, ct);
    }
}
