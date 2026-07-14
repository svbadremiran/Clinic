using Clinic.Sdk.Server.Domain;

namespace Clinic.Domain.StaffAggregate;

public class Staff : EntityBase<StaffId>
{
    private Staff() { }

    private Staff(string firstName, string lastName, string title)
    {
        Id = StaffId.CreateOne();
        FirstName = firstName;
        LastName = lastName;
        Title = title;
    }

    public static Staff Create(string firstName, string lastName, string title)
        => new(firstName, lastName, title);

    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public int MedicalSystemNumber { get; private set; }
    public bool IsActive { get; private set; } = true;

    public void Update(string firstName, string lastName, string title)
    {
        FirstName = firstName;
        LastName = lastName;
        Title = title;
    }

    public void SetMedicalSystemNumber(int number) => MedicalSystemNumber = number;

    public void SetActive(bool isActive) => IsActive = isActive;
}
