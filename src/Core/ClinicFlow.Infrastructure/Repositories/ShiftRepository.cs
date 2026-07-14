using Clinic.Domain.ShiftAggregate;
using Clinic.Sdk.Server.Infrastructure.Repositories;
using Clinic.Sdk.Shared.Attributes;

namespace Clinic.Infrastructure.Repositories;

[ScopedService]
public class ShiftRepository : RepositoryBase<Shift, ShiftId>, IShiftRepository
{
    public ShiftRepository(AppDbContext context) : base(context) { }
}
