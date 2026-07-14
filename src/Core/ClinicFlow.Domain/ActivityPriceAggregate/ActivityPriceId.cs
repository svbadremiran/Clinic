using Clinic.Sdk.Server.Domain;

namespace Clinic.Domain.ActivityPriceAggregate;

public readonly record struct ActivityPriceId(Guid Value)
{
    public static ActivityPriceId CreateOne() => new(Guid.CreateVersion7());
}