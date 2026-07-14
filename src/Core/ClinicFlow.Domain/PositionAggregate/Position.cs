using Clinic.Sdk.Server.Domain;

namespace Clinic.Domain.PositionAggregate;

public class Position : EntityBase<PositionId>
{
    private Position() { }

    private Position(string name)
    {
        Id = PositionId.CreateOne();
        Name = name;
    }

    public static Position Create(string name) => new(name);

    public string Name { get; private set; } = string.Empty;

    public void UpdateName(string newName) => Name = newName;
}
