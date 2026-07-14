using Clinic.Sdk.Server.Domain;

namespace Clinic.Domain.InvoiceDetailAggregate;

public readonly record struct InvoiceDetailId(Guid Value)
{
    public static InvoiceDetailId CreateOne() => new(Guid.CreateVersion7());
}