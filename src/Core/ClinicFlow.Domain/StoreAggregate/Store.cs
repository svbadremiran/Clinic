using Clinic.Sdk.Server.Domain;

namespace Clinic.Domain.StoreAggregate;

public readonly record struct StoreId(Guid Value);
public class Store : EntityBase<StoreId>
{
#pragma warning disable CS8618
    private Store() { }
#pragma warning restore CS8618

    private Store(string title, string slug)
    {
        Id = new StoreId(Guid.CreateVersion7());
        Title = title;
        Slug = slug;
        IsActive = true;
    }

    public static Store Create(string title, string slug) => new(title, slug);

    public string Title { get; private set; }
    public string Slug { get; private set; }
    public bool IsActive { get; private set; }

    public void Update(string title, string slug)
    {
        Title = title;
        Slug = slug;
    }

    public void SetStatus(bool isActive)
    {
        IsActive = isActive;
        Timestamp = DateTime.Now;
    }
}