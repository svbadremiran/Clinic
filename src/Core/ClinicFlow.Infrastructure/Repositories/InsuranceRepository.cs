using Clinic.Domain.InsuranceAggregate;
using Clinic.Sdk.Server.Infrastructure.Repositories;
using Clinic.Sdk.Shared.Attributes;

namespace Clinic.Infrastructure.Repositories;

[ScopedService]
public class InsuranceRepository : RepositoryBase<Insurance, InsuranceId>, IInsuranceRepository
{
    public InsuranceRepository(AppDbContext context) : base(context) { }
}
