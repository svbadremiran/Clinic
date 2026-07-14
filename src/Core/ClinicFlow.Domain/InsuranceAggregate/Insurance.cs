using Clinic.Sdk.Server.Domain;

namespace Clinic.Domain.InsuranceAggregate;

public class Insurance : EntityBase<InsuranceId>
{
    private Insurance() { }

    private Insurance(string name, string tokenId, bool isPrimary)
    {
        Id = InsuranceId.CreateOne();
        Name = name;
        TokenId = tokenId;
        IsPrimary = isPrimary;
    }

    public static Insurance Create(string name, string tokenId, bool isPrimary = false)
        => new(name, tokenId, isPrimary);

    public string Name { get; private set; } = string.Empty;
    public string TokenId { get; private set; } = string.Empty;
    public bool IsPrimary { get; private set; }

    public void Update(string name, string tokenId, bool isPrimary)
    {
        Name = name;
        TokenId = tokenId;
        IsPrimary = isPrimary;
    }
}
