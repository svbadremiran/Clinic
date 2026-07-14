using Clinic.Domain.PositionAggregate;
using Clinic.Sdk.Server.Infrastructure.Repositories;
using Clinic.Sdk.Shared.Attributes;

namespace Clinic.Infrastructure.Repositories;

[ScopedService]
public class PositionRepository : RepositoryBase<Position, PositionId>, IPositionRepository
{
    public PositionRepository(AppDbContext context) : base(context) { }
}
