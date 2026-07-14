using Clinic.Domain.InvoiceAggregate;
using Clinic.Infrastructure.Repositories.Abstractions;
using Clinic.Infrastructure.Specifications.Invoices;
using Clinic.Shared.Abstractions;
using Clinic.Shared.DTOs.Invoices;
using Clinic.Sdk.Shared.Attributes;

namespace Clinic.Application.Services;

[ScopedService]
public class InvoiceService : IInvoiceService
{
    private readonly IInvoiceRepository _repo;

    public InvoiceService(IInvoiceRepository repo) => _repo = repo;

    public async Task<List<InvoiceResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var items = await _repo.ListAsync(ct: ct);
        return items.Select(x => new InvoiceResponse(
            x.Id.Value, x.DayId, x.InsuranceId, x.ReferralType, x.User, x.Quantity,
            x.MaterialCost, x.TotalCost, x.InsuranceDeduction, x.PaidAmount, x.SaveTime,
            x.GroupId, x.PositionId, x.ActivityGroupId, x.IsPrinted, x.Discount,
            x.Notes, x.CardNumber, x.CardAmount)).ToList();
    }

    public async Task<InvoiceResponse> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var spec = new InvoiceByIdSpecification(new InvoiceId(id));
        var item = await _repo.FirstOrDefaultAsync(spec, ct)
            ?? throw new Clinic.Sdk.Server.Shared.Exceptions.NotFoundException("Invoice not found");
        return new InvoiceResponse(
            item.Id.Value, item.DayId, item.InsuranceId, item.ReferralType, item.User, item.Quantity,
            item.MaterialCost, item.TotalCost, item.InsuranceDeduction, item.PaidAmount, item.SaveTime,
            item.GroupId, item.PositionId, item.ActivityGroupId, item.IsPrinted, item.Discount,
            item.Notes, item.CardNumber, item.CardAmount);
    }

    public async Task<Guid> CreateAsync(CreateInvoiceRequest request, CancellationToken ct = default)
    {
        var entity = Invoice.Create(request.DayId, request.InsuranceId, request.ReferralType, request.User,
            request.Quantity, request.MaterialCost, request.TotalCost, request.InsuranceDeduction,
            request.PaidAmount, request.SaveTime, request.GroupId, request.PositionId,
            request.ActivityGroupId, request.IsPrinted, request.Discount, request.Notes,
            request.CardNumber, request.CardAmount);
        await _repo.AddAsync(entity, ct);
        return entity.Id.Value;
    }

    public async Task UpdateAsync(Guid id, UpdateInvoiceRequest request, CancellationToken ct = default)
    {
        var spec = new InvoiceByIdSpecification(new InvoiceId(id));
        var entity = await _repo.FirstOrDefaultAsync(spec, ct)
            ?? throw new Clinic.Sdk.Server.Shared.Exceptions.NotFoundException("Invoice not found");
        entity.Update(request.DayId, request.InsuranceId, request.ReferralType, request.User,
            request.Quantity, request.MaterialCost, request.TotalCost, request.InsuranceDeduction,
            request.PaidAmount, request.SaveTime, request.GroupId, request.PositionId,
            request.ActivityGroupId, request.IsPrinted, request.Discount, request.Notes,
            request.CardNumber, request.CardAmount);
        await _repo.UpdateAsync(entity, ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var spec = new InvoiceByIdSpecification(new InvoiceId(id));
        var entity = await _repo.FirstOrDefaultAsync(spec, ct)
            ?? throw new Clinic.Sdk.Server.Shared.Exceptions.NotFoundException("Invoice not found");
        await _repo.DeleteAsync(entity, ct);
    }
}