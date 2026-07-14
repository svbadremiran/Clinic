using Clinic.Domain.ActivityGroupAggregate;
using Clinic.Sdk.Server.Infrastructure.Repositories;
using Clinic.Sdk.Shared.Attributes;

namespace Clinic.Infrastructure.Repositories;

[ScopedService]
public class ActivityGroupRepository : RepositoryBase<ActivityGroup, ActivityGroupId>, IActivityGroupRepository
{
    public ActivityGroupRepository(AppDbContext context) : base(context) { }
}