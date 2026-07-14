using Clinic.Domain.PaymentAggregate;
using Clinic.Infrastructure.Repositories.Abstractions;
using Clinic.Infrastructure.Specifications.Payments;
using Clinic.Shared.Abstractions;
using Clinic.Shared.DTOs.Payments;
using Clinic.Sdk.Shared.Attributes;

namespace Clinic.Application.Services;

[ScopedService]
public class PaymentService : IPaymentService
{
    private readonly IPaymentRepository _repo;

    public PaymentService(IPaymentRepository repo) => _repo = repo;

    public async Task<List<PaymentResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var spec = new PaymentsDefaultSpecification();
        var items = await _repo.ListAsync(spec, ct);
        return items.Select(x => new PaymentResponse(x.Id.Value, x.StaffId.Value, x.Date, x.Amount, x.Notes)).ToList();
    }

    public async Task<PaymentResponse> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var spec = new PaymentByIdSpecification(new PaymentId(id));
        var item = await _repo.FirstOrDefaultAsync(spec, ct)
            ?? throw new Clinic.Sdk.Server.Shared.Exceptions.NotFoundException("Payment not found");
        return new PaymentResponse(item.Id.Value, item.StaffId.Value, item.Date, item.Amount, item.Notes);
    }

    public async Task<List<PaymentResponse>> GetByStaffAsync(Guid staffId, CancellationToken ct = default)
    {
        var spec = new PaymentsByStaffSpecification(new StaffId(staffId));
        var items = await _repo.ListAsync(spec, ct);
        return items.Select(x => new PaymentResponse(x.Id.Value, x.StaffId.Value, x.Date, x.Amount, x.Notes)).ToList();
    }

    public async Task<Guid> CreateAsync(CreatePaymentRequest request, CancellationToken ct = default)
    {
        var entity = Payment.Create(new StaffId(request.StaffId), request.Date, request.Amount, request.Notes);
        await _repo.AddAsync(entity, ct);
        return entity.Id.Value;
    }

    public async Task UpdateAsync(Guid id, UpdatePaymentRequest request, CancellationToken ct = default)
    {
        var spec = new PaymentByIdSpecification(new PaymentId(id));
        var entity = await _repo.FirstOrDefaultAsync(spec, ct)
            ?? throw new Clinic.Sdk.Server.Shared.Exceptions.NotFoundException("Payment not found");
        entity.Update(new StaffId(request.StaffId), request.Date, request.Amount, request.Notes);
        await _repo.UpdateAsync(entity, ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var spec = new PaymentByIdSpecification(new PaymentId(id));
        var entity = await _repo.FirstOrDefaultAsync(spec, ct)
            ?? throw new Clinic.Sdk.Server.Shared.Exceptions.NotFoundException("Payment not found");
        await _repo.DeleteAsync(entity, ct);
    }
}