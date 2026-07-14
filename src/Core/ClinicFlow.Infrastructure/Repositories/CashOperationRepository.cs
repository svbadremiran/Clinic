using Clinic.Domain.CashOperationAggregate;
using Clinic.Sdk.Server.Infrastructure.Repositories;
using Clinic.Sdk.Shared.Attributes;

namespace Clinic.Infrastructure.Repositories;

[ScopedService]
public class CashOperationRepository : RepositoryBase<CashOperation, CashOperationId>, ICashOperationRepository
{
    public CashOperationRepository(AppDbContext context) : base(context) { }
}