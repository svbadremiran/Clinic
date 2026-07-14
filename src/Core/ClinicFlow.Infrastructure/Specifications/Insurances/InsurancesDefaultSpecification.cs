using Clinic.Domain.InsuranceAggregate;
using Clinic.Sdk.Server.Infrastructure.Specifications;

namespace Clinic.Infrastructure.Specifications.Insurances;

public class InsurancesDefaultSpecification : SpecificationBase<Insurance>
{
    public InsurancesDefaultSpecification()
    {
        AddOrderBy(x => x.Name);
    }
}
