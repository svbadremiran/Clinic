namespace Clinic.Shared.Abstractions;

public interface IStoreContext
{
    Guid? GetStoreId();
    void SetStoreId(Guid? storeId);
}
