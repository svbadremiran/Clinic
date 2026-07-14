using Clinic.Domain.InsuranceAggregate;
using Clinic.Sdk.Server.Infrastructure.Specifications;

namespace Clinic.Infrastructure.Specifications.Insurances;

public class InsuranceByIdSpecification : SpecificationBase<Insurance>
{
    public InsuranceByIdSpecification(InsuranceId id)
    {
        AddCriteria(x => x.Id == id);
    }
}
