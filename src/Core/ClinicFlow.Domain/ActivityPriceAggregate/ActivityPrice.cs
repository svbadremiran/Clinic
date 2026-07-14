using Clinic.Domain.ActivityAggregate;
using Clinic.Domain.InsuranceAggregate;
using Clinic.Sdk.Server.Domain;

namespace Clinic.Domain.ActivityPriceAggregate;

public class ActivityPrice : EntityBase<ActivityPriceId>
{
    private ActivityPrice() { }

    private ActivityPrice(ActivityId activityId, InsuranceId insuranceId, int payPercent, int discountPercent, decimal price, decimal? totalPrice, decimal? staffPercent)
    {
        Id = ActivityPriceId.CreateOne();
        ActivityId = activityId;
        InsuranceId = insuranceId;
        PayPercent = payPercent;
        DiscountPercent = discountPercent;
        Price = price;
        TotalPrice = totalPrice;
        StaffPercent = staffPercent;
    }

    public static ActivityPrice Create(ActivityId activityId, InsuranceId insuranceId, int payPercent = 0, int discountPercent = 0, decimal price = 0, decimal? totalPrice = null, decimal? staffPercent = null)
        => new(activityId, insuranceId, payPercent, discountPercent, price, totalPrice, staffPercent);

    public ActivityId ActivityId { get; private set; }
    public InsuranceId InsuranceId { get; private set; }
    public int PayPercent { get; private set; }
    public int DiscountPercent { get; private set; }
    public decimal Price { get; private set; }
    public decimal? TotalPrice { get; private set; }
    public decimal? StaffPercent { get; private set; }

    public void Update(int payPercent, int discountPercent, decimal price, decimal? totalPrice, decimal? staffPercent)
    {
        PayPercent = payPercent;
        DiscountPercent = discountPercent;
        Price = price;
        TotalPrice = totalPrice;
        StaffPercent = staffPercent;
    }
}