using Clinic.Sdk.Server.Domain;

namespace Clinic.Domain.CashOperationAggregate;

public class CashOperation : EntityBase<CashOperationId>
{
    private CashOperation() { }

    private CashOperation(string date, decimal amount, int type, string? user, string? shift, string? dateShift, int? typeKasr, int? debtId, string? notes, string? title, int? factorId)
    {
        Id = CashOperationId.CreateOne();
        Date = date;
        Amount = amount;
        Type = type;
        User = user;
        Shift = shift;
        DateShift = dateShift;
        TypeKasr = typeKasr;
        DebtId = debtId;
        Notes = notes;
        Title = title;
        FactorId = factorId;
    }

    public static CashOperation Create(
        string date, decimal amount, int type, string? user = null,
        string? shift = null, string? dateShift = null, int? typeKasr = null,
        int? debtId = null, string? notes = null, string? title = null, int? factorId = null)
        => new(date, amount, type, user, shift, dateShift, typeKasr, debtId, notes, title, factorId);

    public string Date { get; private set; } = string.Empty;
    public decimal Amount { get; private set; }
    public int Type { get; private set; }
    public string? User { get; private set; }
    public string? Shift { get; private set; }
    public string? DateShift { get; private set; }
    public int? TypeKasr { get; private set; }
    public int? DebtId { get; private set; }
    public string? Notes { get; private set; }
    public string? Title { get; private set; }
    public int? FactorId { get; private set; }
}