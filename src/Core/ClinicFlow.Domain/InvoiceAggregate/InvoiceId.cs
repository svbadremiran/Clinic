using Clinic.Sdk.Server.Domain;

namespace Clinic.Domain.InvoiceAggregate;

public readonly record struct InvoiceId(Guid Value)
{
    public static InvoiceId CreateOne() => new(Guid.CreateVersion7());
}