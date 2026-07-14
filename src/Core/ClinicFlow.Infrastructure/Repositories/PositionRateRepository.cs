using Clinic.Domain.PositionRateAggregate;
using Clinic.Sdk.Server.Infrastructure.Repositories;
using Clinic.Sdk.Shared.Attributes;

namespace Clinic.Infrastructure.Repositories;

[ScopedService]
public class PositionRateRepository : RepositoryBase<PositionRate, PositionRateId>, IPositionRateRepository
{
    public PositionRateRepository(AppDbContext context) : base(context) { }
}