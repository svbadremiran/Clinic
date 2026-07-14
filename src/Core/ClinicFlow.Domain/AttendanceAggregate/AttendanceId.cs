using Clinic.Sdk.Server.Domain;

namespace Clinic.Domain.AttendanceAggregate;

public readonly record struct AttendanceId(Guid Value)
{
    public static AttendanceId CreateOne() => new(Guid.CreateVersion7());
}