using Clinic.Domain.StaffAggregate;
using Clinic.Sdk.Server.Infrastructure.Specifications;

namespace Clinic.Infrastructure.Specifications.Staff;

public class StaffDefaultSpecification : SpecificationBase<Staff>
{
    public StaffDefaultSpecification()
    {
        AddCriteria(x => x.IsActive);
        AddOrderBy(x => x.LastName);
    }
}
