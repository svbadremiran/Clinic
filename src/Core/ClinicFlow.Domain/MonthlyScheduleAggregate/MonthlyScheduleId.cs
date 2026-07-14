using Clinic.Sdk.Server.Domain;

namespace Clinic.Domain.MonthlyScheduleAggregate;

public readonly record struct MonthlyScheduleId(Guid Value)
{
    public static MonthlyScheduleId CreateOne() => new(Guid.CreateVersion7());
}