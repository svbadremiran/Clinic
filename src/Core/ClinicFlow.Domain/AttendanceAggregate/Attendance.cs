using Clinic.Domain.ShiftAggregate;
using Clinic.Domain.PositionAggregate;
using Clinic.Domain.StaffAggregate;
using Clinic.Sdk.Server.Domain;

namespace Clinic.Domain.AttendanceAggregate;

public class Attendance : EntityBase<AttendanceId>
{
    private Attendance() { }

    private Attendance(string date, ShiftId shiftId, PositionId positionId, StaffId staffId, string? startTime, string? endTime)
    {
        Id = AttendanceId.CreateOne();
        Date = date;
        ShiftId = shiftId;
        PositionId = positionId;
        StaffId = staffId;
        StartTime = startTime;
        EndTime = endTime;
    }

    public static Attendance Create(string date, ShiftId shiftId, PositionId positionId, StaffId staffId, string? startTime = null, string? endTime = null)
        => new(date, shiftId, positionId, staffId, startTime, endTime);

    public string Date { get; private set; } = string.Empty;
    public ShiftId ShiftId { get; private set; }
    public PositionId PositionId { get; private set; }
    public StaffId StaffId { get; private set; }
    public string? StartTime { get; private set; }
    public string? EndTime { get; private set; }
    public double? TimeLengthPercent { get; private set; }
    public decimal Amount { get; private set; }

    public void UpdateTimes(string? startTime, string? endTime)
    {
        StartTime = startTime;
        EndTime = endTime;
    }

    public void SetCalculatedValues(double? timeLengthPercent, decimal amount)
    {
        TimeLengthPercent = timeLengthPercent;
        Amount = amount;
    }
}