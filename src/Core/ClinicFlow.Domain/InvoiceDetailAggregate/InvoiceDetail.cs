using Clinic.Domain.InvoiceAggregate;
using Clinic.Domain.StaffAggregate;
using Clinic.Domain.PositionAggregate;
using Clinic.Sdk.Server.Domain;

namespace Clinic.Domain.InvoiceDetailAggregate;

public class InvoiceDetail : EntityBase<InvoiceDetailId>
{
    private InvoiceDetail() { }

    private InvoiceDetail(InvoiceId invoiceId, StaffId staffId, decimal amount, PositionId positionId)
    {
        Id = InvoiceDetailId.CreateOne();
        InvoiceId = invoiceId;
        StaffId = staffId;
        Amount = amount;
        PositionId = positionId;
    }

    public static InvoiceDetail Create(InvoiceId invoiceId, StaffId staffId, decimal amount, PositionId positionId)
        => new(invoiceId, staffId, amount, positionId);

    public InvoiceId InvoiceId { get; private set; }
    public StaffId StaffId { get; private set; }
    public decimal Amount { get; private set; }
    public PositionId PositionId { get; private set; }
}