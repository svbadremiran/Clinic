using Clinic.Sdk.Server.Domain;

namespace Clinic.Domain.ActivityAggregate;

public readonly record struct ActivityId(Guid Value)
{
    public static ActivityId CreateOne() => new(Guid.CreateVersion7());
}
