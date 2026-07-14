using Clinic.Sdk.Server.Domain;

namespace Clinic.Domain.WeeklyScheduleAggregate;

public readonly record struct WeeklyScheduleId(Guid Value)
{
    public static WeeklyScheduleId CreateOne() => new(Guid.CreateVersion7());
}