using Clinic.Domain.ShiftAggregate;
using Clinic.Domain.PositionAggregate;
using Clinic.Domain.StaffAggregate;
using Clinic.Sdk.Server.Domain;

namespace Clinic.Domain.WeeklyScheduleAggregate;

public class WeeklySchedule : EntityBase<WeeklyScheduleId>
{
    private WeeklySchedule() { }

    private WeeklySchedule(string date, ShiftId shiftId, PositionId positionId, StaffId staffId)
    {
        Id = WeeklyScheduleId.CreateOne();
        Date = date;
        ShiftId = shiftId;
        PositionId = positionId;
        StaffId = staffId;
    }

    public static WeeklySchedule Create(string date, ShiftId shiftId, PositionId positionId, StaffId staffId)
        => new(date, shiftId, positionId, staffId);

    public string Date { get; private set; } = string.Empty;
    public ShiftId ShiftId { get; private set; }
    public PositionId PositionId { get; private set; }
    public StaffId StaffId { get; private set; }
}