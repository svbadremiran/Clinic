using Clinic.Sdk.Server.Domain;

namespace Clinic.Domain.ActivityGroupAggregate;

public readonly record struct ActivityGroupId(Guid Value)
{
    public static ActivityGroupId CreateOne() => new(Guid.CreateVersion7());
}
