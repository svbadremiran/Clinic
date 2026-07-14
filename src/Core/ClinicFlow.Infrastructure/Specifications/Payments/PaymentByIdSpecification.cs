using Clinic.Domain.PaymentAggregate;
using Clinic.Domain.StaffAggregate;
using Clinic.Sdk.Server.Infrastructure.Specifications;

namespace Clinic.Infrastructure.Specifications.Payments;

public class PaymentByIdSpecification : SpecificationBase<Payment>
{
    public PaymentByIdSpecification(PaymentId id)
    {
        AddCriteria(x => x.Id == id);
    }
}

public class PaymentsByStaffSpecification : SpecificationBase<Payment>
{
    public PaymentsByStaffSpecification(StaffId staffId)
    {
        AddCriteria(x => x.StaffId == staffId);
        AddOrderByDescending(x => x.Date);
    }
}

public class PaymentsDefaultSpecification : SpecificationBase<Payment>
{
    public PaymentsDefaultSpecification()
    {
        AddOrderByDescending(x => x.Date);
    }
}