using Clinic.Domain.CashOperationAggregate;
using Clinic.Sdk.Server.Infrastructure.Specifications;

namespace Clinic.Infrastructure.Specifications.CashOperations;

public class CashOperationByIdSpecification : SpecificationBase<CashOperation>
{
    public CashOperationByIdSpecification(CashOperationId id)
    {
        AddCriteria(x => x.Id == id);
    }
}

public class CashOperationsDefaultSpecification : SpecificationBase<CashOperation>
{
    public CashOperationsDefaultSpecification()
    {
        AddOrderByDescending(x => x.Date);
    }
}