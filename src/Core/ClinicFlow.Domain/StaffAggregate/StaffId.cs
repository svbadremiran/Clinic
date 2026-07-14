using Clinic.Sdk.Server.Domain;

namespace Clinic.Domain.StaffAggregate;

public readonly record struct StaffId(Guid Value)
{
    public static StaffId CreateOne() => new(Guid.CreateVersion7());
}
