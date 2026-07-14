using Clinic.Domain.ActivityAggregate;
using Clinic.Domain.PositionAggregate;
using Clinic.Domain.ShiftAggregate;
using Clinic.Sdk.Server.Domain;

namespace Clinic.Domain.PositionRateAggregate;

public class PositionRate : EntityBase<PositionRateId>
{
    private PositionRate() { }

    private PositionRate(ActivityId activityId, PositionId positionId, ShiftId shiftId, int percentage, int referralCondition, int fixedAmount)
    {
        Id = PositionRateId.CreateOne();
        ActivityId = activityId;
        PositionId = positionId;
        ShiftId = shiftId;
        Percentage = percentage;
        ReferralCondition = referralCondition;
        FixedAmount = fixedAmount;
    }

    public static PositionRate Create(ActivityId activityId, PositionId positionId, ShiftId shiftId, int percentage = 0, int referralCondition = 0, int fixedAmount = 0)
        => new(activityId, positionId, shiftId, percentage, referralCondition, fixedAmount);

    public ActivityId ActivityId { get; private set; }
    public PositionId PositionId { get; private set; }
    public ShiftId ShiftId { get; private set; }
    public int Percentage { get; private set; }
    public int ReferralCondition { get; private set; }
    public int FixedAmount { get; private set; }

    public void Update(int percentage, int referralCondition, int fixedAmount)
    {
        Percentage = percentage;
        ReferralCondition = referralCondition;
        FixedAmount = fixedAmount;
    }
}