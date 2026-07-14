using Clinic.Domain.ActivityAggregate;
using Clinic.Sdk.Server.Infrastructure.Repositories;
using Clinic.Sdk.Shared.Attributes;

namespace Clinic.Infrastructure.Repositories;

[ScopedService]
public class ActivityRepository : RepositoryBase<Activity, ActivityId>, IActivityRepository
{
    public ActivityRepository(AppDbContext context) : base(context) { }
}