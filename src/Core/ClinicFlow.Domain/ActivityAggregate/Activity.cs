using Clinic.Domain.ActivityGroupAggregate;
using Clinic.Sdk.Server.Domain;

namespace Clinic.Domain.ActivityAggregate;

public class Activity : EntityBase<ActivityId>
{
    private Activity() { }

    private Activity(string name, ActivityGroupId groupId, decimal? freePrice, bool hasMaterialCost, string? abbreviation)
    {
        Id = ActivityId.CreateOne();
        Name = name;
        GroupId = groupId;
        FreePrice = freePrice;
        HasMaterialCost = hasMaterialCost;
        Abbreviation = abbreviation;
    }

    public static Activity Create(string name, ActivityGroupId groupId, decimal? freePrice = null, bool hasMaterialCost = false, string? abbreviation = null)
        => new(name, groupId, freePrice, hasMaterialCost, abbreviation);

    public string Name { get; private set; } = string.Empty;
    public ActivityGroupId GroupId { get; private set; }
    public decimal? FreePrice { get; private set; }
    public bool HasMaterialCost { get; private set; }
    public string? Abbreviation { get; private set; }

    public void Update(string name, ActivityGroupId groupId, decimal? freePrice, bool hasMaterialCost, string? abbreviation)
    {
        Name = name;
        GroupId = groupId;
        FreePrice = freePrice;
        HasMaterialCost = hasMaterialCost;
        Abbreviation = abbreviation;
    }
}
