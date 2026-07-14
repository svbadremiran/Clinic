using Microsoft.EntityFrameworkCore.Storage;

namespace Clinic.Sdk.Server.Application.Abstractions;

public interface ITransactionContext
{
    Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
}
