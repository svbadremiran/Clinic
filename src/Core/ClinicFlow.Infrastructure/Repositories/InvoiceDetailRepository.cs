using Clinic.Domain.InvoiceDetailAggregate;
using Clinic.Sdk.Server.Infrastructure.Repositories;
using Clinic.Sdk.Shared.Attributes;

namespace Clinic.Infrastructure.Repositories;

[ScopedService]
public class InvoiceDetailRepository : RepositoryBase<InvoiceDetail, InvoiceDetailId>, IInvoiceDetailRepository
{
    public InvoiceDetailRepository(AppDbContext context) : base(context) { }
}