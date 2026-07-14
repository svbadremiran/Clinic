using Clinic.Domain.PaymentAggregate;
using Clinic.Sdk.Server.Infrastructure.Repositories;
using Clinic.Sdk.Shared.Attributes;

namespace Clinic.Infrastructure.Repositories;

[ScopedService]
public class PaymentRepository : RepositoryBase<Payment, PaymentId>, IPaymentRepository
{
    public PaymentRepository(AppDbContext context) : base(context) { }
}