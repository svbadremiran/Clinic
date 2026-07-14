using Clinic.Sdk.Server.Domain;

namespace Clinic.Domain.PaymentAggregate;

public readonly record struct PaymentId(Guid Value)
{
    public static PaymentId CreateOne() => new(Guid.CreateVersion7());
}