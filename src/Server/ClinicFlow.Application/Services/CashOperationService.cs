using Clinic.Domain.CashOperationAggregate;
using Clinic.Infrastructure.Repositories.Abstractions;
using Clinic.Infrastructure.Specifications.CashOperations;
using Clinic.Shared.Abstractions;
using Clinic.Shared.DTOs.CashOperations;
using Clinic.Sdk.Shared.Attributes;

namespace Clinic.Application.Services;

[ScopedService]
public class CashOperationService : ICashOperationService
{
    private readonly ICashOperationRepository _repo;

    public CashOperationService(ICashOperationRepository repo) => _repo = repo;

    public async Task<List<CashOperationResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var spec = new CashOperationsDefaultSpecification();
        var items = await _repo.ListAsync(spec, ct);
        return items.Select(x => new CashOperationResponse(x.Id.Value, x.Date, x.Amount, x.Type, x.User, x.Shift, x.DateShift, x.TypeKasr, x.DebtId, x.Notes, x.Title, x.FactorId)).ToList();
    }

    public async Task<CashOperationResponse> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var spec = new CashOperationByIdSpecification(new CashOperationId(id));
        var item = await _repo.FirstOrDefaultAsync(spec, ct)
            ?? throw new Clinic.Sdk.Server.Shared.Exceptions.NotFoundException("CashOperation not found");
        return new CashOperationResponse(item.Id.Value, item.Date, item.Amount, item.Type, item.User, item.Shift, item.DateShift, item.TypeKasr, item.DebtId, item.Notes, item.Title, item.FactorId);
    }

    public async Task<Guid> CreateAsync(CreateCashOperationRequest request, CancellationToken ct = default)
    {
        var entity = CashOperation.Create(request.Date, request.Amount, request.Type, request.User, request.Shift, request.DateShift, request.TypeKasr, request.DebtId, request.Notes, request.Title, request.FactorId);
        await _repo.AddAsync(entity, ct);
        return entity.Id.Value;
    }

    public async Task UpdateAsync(Guid id, UpdateCashOperationRequest request, CancellationToken ct = default)
    {
        var spec = new CashOperationByIdSpecification(new CashOperationId(id));
        var entity = await _repo.FirstOrDefaultAsync(spec, ct)
            ?? throw new Clinic.Sdk.Server.Shared.Exceptions.NotFoundException("CashOperation not found");
        entity.Update(request.Date, request.Amount, request.Type, request.User, request.Shift, request.DateShift, request.TypeKasr, request.DebtId, request.Notes, request.Title, request.FactorId);
        await _repo.UpdateAsync(entity, ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var spec = new CashOperationByIdSpecification(new CashOperationId(id));
        var entity = await _repo.FirstOrDefaultAsync(spec, ct)
            ?? throw new Clinic.Sdk.Server.Shared.Exceptions.NotFoundException("CashOperation not found");
        await _repo.DeleteAsync(entity, ct);
    }
}