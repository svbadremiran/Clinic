using Clinic.Domain.ActivityGroupAggregate;
using Clinic.Sdk.Server.Infrastructure.Specifications;

namespace Clinic.Infrastructure.Specifications.ActivityGroups;

public class ActivityGroupByIdSpecification : SpecificationBase<ActivityGroup>
{
    public ActivityGroupByIdSpecification(ActivityGroupId id)
    {
        AddCriteria(x => x.Id == id);
    }
}