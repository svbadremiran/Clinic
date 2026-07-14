using Clinic.Sdk.Server.Domain;

namespace Clinic.Domain.CashOperationAggregate;

public readonly record struct CashOperationId(Guid Value)
{
    public static CashOperationId CreateOne() => new(Guid.CreateVersion7());
}