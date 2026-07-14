using Clinic.Domain.PaymentAggregate;
using Clinic.Sdk.Server.Infrastructure.Repositories;

namespace Clinic.Infrastructure.Repositories.Abstractions;

public interface IPaymentRepository : IRepository<Payment> { }