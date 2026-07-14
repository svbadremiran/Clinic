using Clinic.Domain.PositionAggregate;
using Clinic.Sdk.Server.Infrastructure.Specifications;

namespace Clinic.Infrastructure.Specifications.Positions;

public class PositionsDefaultSpecification : SpecificationBase<Position>
{
    public PositionsDefaultSpecification()
    {
        AddOrderBy(x => x.Name);
    }
}
