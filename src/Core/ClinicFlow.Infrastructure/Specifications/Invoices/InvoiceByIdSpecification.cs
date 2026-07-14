using Clinic.Domain.InvoiceAggregate;
using Clinic.Sdk.Server.Infrastructure.Specifications;

namespace Clinic.Infrastructure.Specifications.Invoices;

public class InvoiceByIdSpecification : SpecificationBase<Invoice>
{
    public InvoiceByIdSpecification(InvoiceId id)
    {
        AddCriteria(x => x.Id == id);
    }
}

public class InvoicesDefaultSpecification : SpecificationBase<Invoice>
{
    public InvoicesDefaultSpecification()
    {
        AddOrderByDescending(x => x.SaveTime);
    }
}