using Clinic.Sdk.Server.Domain;

namespace Clinic.Domain.ActivityGroupAggregate;

public class ActivityGroup : EntityBase<ActivityGroupId>
{
    private ActivityGroup() { }

    private ActivityGroup(string name)
    {
        Id = ActivityGroupId.CreateOne();
        Name = name;
    }

    public static ActivityGroup Create(string name) => new(name);

    public string Name { get; private set; } = string.Empty;

    public void UpdateName(string newName) => Name = newName;
}
