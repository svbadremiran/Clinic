using Clinic.Domain.PositionAggregate;
using Clinic.Sdk.Server.Infrastructure.Specifications;

namespace Clinic.Infrastructure.Specifications.Positions;

public class PositionByIdSpecification : SpecificationBase<Position>
{
    public PositionByIdSpecification(PositionId id)
    {
        AddCriteria(x => x.Id == id);
    }
}
