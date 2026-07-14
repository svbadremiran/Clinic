using Clinic.Sdk.Server.Domain;

namespace Clinic.Domain.InsuranceAggregate;

public readonly record struct InsuranceId(Guid Value)
{
    public static InsuranceId CreateOne() => new(Guid.CreateVersion7());
}
