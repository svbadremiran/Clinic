using Clinic.Domain.ShiftAggregate;
using Clinic.Sdk.Server.Infrastructure.Specifications;

namespace Clinic.Infrastructure.Specifications.Shifts;

public class ShiftsDefaultSpecification : SpecificationBase<Shift>
{
    public ShiftsDefaultSpecification()
    {
        AddOrderBy(x => x.Name);
    }
}
