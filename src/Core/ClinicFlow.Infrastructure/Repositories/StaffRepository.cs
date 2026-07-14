using Clinic.Domain.StaffAggregate;
using Clinic.Sdk.Server.Infrastructure.Repositories;
using Clinic.Sdk.Shared.Attributes;

namespace Clinic.Infrastructure.Repositories;

[ScopedService]
public class StaffRepository : RepositoryBase<Staff, StaffId>, IStaffRepository
{
    public StaffRepository(AppDbContext context) : base(context) { }
}
