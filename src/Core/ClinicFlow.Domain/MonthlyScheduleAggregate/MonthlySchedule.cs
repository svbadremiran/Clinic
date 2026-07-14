using Clinic.Domain.ShiftAggregate;
using Clinic.Domain.PositionAggregate;
using Clinic.Domain.StaffAggregate;
using Clinic.Sdk.Server.Domain;

namespace Clinic.Domain.MonthlyScheduleAggregate;

public class MonthlySchedule : EntityBase<MonthlyScheduleId>
{
#pragma warning disable IDE0051
    private MonthlySchedule() { }
#pragma warning restore IDE0051

    private MonthlySchedule(string date, ShiftId shiftId, PositionId positionId, StaffId staffId)
    {
        Id = MonthlyScheduleId.CreateOne();
        Date = date;
        ShiftId = shiftId;
        PositionId = positionId;
        StaffId = staffId;
    }

    public static MonthlySchedule Create(string date, ShiftId shiftId, PositionId positionId, StaffId staffId)
        => new(date, shiftId, positionId, staffId);

    public string Date { get; private set; } = string.Empty;
    public ShiftId ShiftId { get; private set; }
    public PositionId PositionId { get; private set; }
    public StaffId StaffId { get; private set; }
    public string? LastModifiedBy { get; private set; }

    public void Update(ShiftId shiftId, PositionId positionId, StaffId staffId, string? modifiedBy)
    {
        ShiftId = shiftId;
        PositionId = positionId;
        StaffId = staffId;
        LastModifiedBy = modifiedBy;
    }
}