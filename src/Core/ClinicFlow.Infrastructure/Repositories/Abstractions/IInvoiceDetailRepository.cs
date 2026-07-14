using Clinic.Domain.InvoiceDetailAggregate;
using Clinic.Sdk.Server.Infrastructure.Repositories;

namespace Clinic.Infrastructure.Repositories.Abstractions;

public interface IInvoiceDetailRepository : IRepository<InvoiceDetail> { }