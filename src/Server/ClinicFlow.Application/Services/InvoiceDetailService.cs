using Clinic.Domain.InvoiceDetailAggregate;
using Clinic.Infrastructure.Repositories.Abstractions;
using Clinic.Shared.Abstractions;
using Clinic.Shared.DTOs.InvoiceDetails;
using Clinic.Sdk.Shared.Attributes;

namespace Clinic.Application.Services;

[ScopedService]
public class InvoiceDetailService : IInvoiceDetailService
{
    private readonly IInvoiceDetailRepository _repo;

    public InvoiceDetailService(IInvoiceDetailRepository repo) => _repo = repo;

    public async Task<List<InvoiceDetailResponse>> GetByInvoiceAsync(Guid invoiceId, CancellationToken ct = default)
    {
        var items = await _repo.ListAsync(new InvoiceDetailsByInvoiceSpecification(new InvoiceId(invoiceId)), ct);
        return items.Select(x => new InvoiceDetailResponse(x.Id.Value, x.InvoiceId.Value, x.StaffId.Value, x.Amount, x.PositionId.Value)).ToList();
    }

    public async Task<Guid> CreateAsync(CreateInvoiceDetailRequest request, CancellationToken ct = default)
    {
        var entity = InvoiceDetail.Create(new InvoiceId(request.InvoiceId), new StaffId(request.StaffId), request.Amount, new PositionId(request.PositionId));
        await _repo.AddAsync(entity, ct);
        return entity.Id.Value;
    }

    public async Task UpdateAsync(Guid id, UpdateInvoiceDetailRequest request, CancellationToken ct = default)
    {
        var spec = new InvoiceDetailByIdSpecification(new InvoiceDetailId(id));
        var entity = await _repo.FirstOrDefaultAsync(spec, ct)
            ?? throw new Clinic.Sdk.Server.Shared.Exceptions.NotFoundException("InvoiceDetail not found");
        entity.Update(new InvoiceId(request.InvoiceId), new StaffId(request.StaffId), request.Amount, new PositionId(request.PositionId));
        await _repo.UpdateAsync(entity, ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var spec = new InvoiceDetailByIdSpecification(new InvoiceDetailId(id));
        var entity = await _repo.FirstOrDefaultAsync(spec, ct)
            ?? throw new Clinic.Sdk.Server.Shared.Exceptions.NotFoundException("InvoiceDetail not found");
        await _repo.DeleteAsync(entity, ct);
    }
}