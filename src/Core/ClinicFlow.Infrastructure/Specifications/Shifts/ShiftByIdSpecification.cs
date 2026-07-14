using Clinic.Domain.ShiftAggregate;
using Clinic.Sdk.Server.Infrastructure.Specifications;

namespace Clinic.Infrastructure.Specifications.Shifts;

public class ShiftByIdSpecification : SpecificationBase<Shift>
{
    public ShiftByIdSpecification(ShiftId id)
    {
        AddCriteria(x => x.Id == id);
    }
}
