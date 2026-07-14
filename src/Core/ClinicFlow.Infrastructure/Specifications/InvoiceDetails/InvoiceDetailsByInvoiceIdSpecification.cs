using Clinic.Domain.InvoiceDetailAggregate;
using Clinic.Domain.InvoiceAggregate;
using Clinic.Sdk.Server.Infrastructure.Specifications;

namespace Clinic.Infrastructure.Specifications.InvoiceDetails;

public class InvoiceDetailsByInvoiceIdSpecification : SpecificationBase<InvoiceDetail>
{
    public InvoiceDetailsByInvoiceIdSpecification(InvoiceId invoiceId)
    {
        AddCriteria(x => x.InvoiceId == invoiceId);
    }
}