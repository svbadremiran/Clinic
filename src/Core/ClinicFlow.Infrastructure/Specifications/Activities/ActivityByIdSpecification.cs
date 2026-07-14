using Clinic.Domain.ActivityAggregate;
using Clinic.Sdk.Server.Infrastructure.Specifications;

namespace Clinic.Infrastructure.Specifications.Activities;

public class ActivityByIdSpecification : SpecificationBase<Activity>
{
    public ActivityByIdSpecification(ActivityId id)
    {
        AddCriteria(x => x.Id == id);
    }
}

public class ActivitiesByGroupSpecification : SpecificationBase<Activity>
{
    public ActivitiesByGroupSpecification(ActivityGroupId groupId)
    {
        AddCriteria(x => x.GroupId == groupId);
        AddOrderBy(x => x.Name);
    }
}