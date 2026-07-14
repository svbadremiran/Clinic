using Clinic.Domain.StaffAggregate;
using Clinic.Sdk.Server.Domain;

namespace Clinic.Domain.PaymentAggregate;

public class Payment : EntityBase<PaymentId>
{
    private Payment() { }

    private Payment(StaffId staffId, DateTime date, decimal amount, string? notes)
    {
        Id = PaymentId.CreateOne();
        StaffId = staffId;
        Date = date;
        Amount = amount;
        Notes = notes;
    }

    public static Payment Create(StaffId staffId, DateTime date, decimal amount, string? notes = null)
        => new(staffId, date, amount, notes);

    public StaffId StaffId { get; private set; }
    public DateTime Date { get; private set; }
    public decimal Amount { get; private set; }
    public string? Notes { get; private set; }
}