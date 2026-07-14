using Clinic.Domain.StaffAggregate;
using Clinic.Sdk.Server.Infrastructure.Specifications;

namespace Clinic.Infrastructure.Specifications.Staff;

public class StaffByIdSpecification : SpecificationBase<Staff>
{
    public StaffByIdSpecification(StaffId id)
    {
        AddCriteria(x => x.Id == id);
    }
}
