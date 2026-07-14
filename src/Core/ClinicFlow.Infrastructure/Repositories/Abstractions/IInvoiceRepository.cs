using Clinic.Domain.InvoiceAggregate;
using Clinic.Sdk.Server.Infrastructure.Repositories;

namespace Clinic.Infrastructure.Repositories.Abstractions;

public interface IInvoiceRepository : IRepository<Invoice> { }