using Clinic.Domain.CashOperationAggregate;
using Clinic.Sdk.Server.Infrastructure.Repositories;

namespace Clinic.Infrastructure.Repositories.Abstractions;

public interface ICashOperationRepository : IRepository<CashOperation> { }