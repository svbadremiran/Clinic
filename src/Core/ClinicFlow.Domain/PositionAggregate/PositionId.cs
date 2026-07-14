using Clinic.Sdk.Server.Domain;

namespace Clinic.Domain.PositionAggregate;

public readonly record struct PositionId(Guid Value)
{
    public static PositionId CreateOne() => new(Guid.CreateVersion7());
}
