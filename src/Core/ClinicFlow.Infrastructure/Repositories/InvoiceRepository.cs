using Clinic.Domain.InvoiceAggregate;
using Clinic.Sdk.Server.Infrastructure.Repositories;
using Clinic.Sdk.Shared.Attributes;

namespace Clinic.Infrastructure.Repositories;

[ScopedService]
public class InvoiceRepository : RepositoryBase<Invoice, InvoiceId>, IInvoiceRepository
{
    public InvoiceRepository(AppDbContext context) : base(context) { }
}