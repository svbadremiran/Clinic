using Clinic.Sdk.Server.Domain;

namespace Clinic.Domain.PositionRateAggregate;

public readonly record struct PositionRateId(Guid Value)
{
    public static PositionRateId CreateOne() => new(Guid.CreateVersion7());
}