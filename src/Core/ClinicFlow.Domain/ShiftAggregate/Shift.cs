using Clinic.Sdk.Server.Domain;

namespace Clinic.Domain.ShiftAggregate;

public class Shift : EntityBase<ShiftId>
{
    private Shift() { }

    private Shift(string name, int hours)
    {
        Id = ShiftId.CreateOne();
        Name = name;
        Hours = hours;
    }

    public static Shift Create(string name, int hours) => new(name, hours);

    public string Name { get; private set; } = string.Empty;
    public int Hours { get; private set; }

    public void Update(string name, int hours)
    {
        Name = name;
        Hours = hours;
    }
}
