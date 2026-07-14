using Clinic.Sdk.Server.Domain;

namespace Clinic.Domain.ShiftAggregate;

public readonly record struct ShiftId(Guid Value)
{
    public static ShiftId CreateOne() => new(Guid.CreateVersion7());
}
