using Clinic.Domain.PositionRateAggregate;
using Clinic.Sdk.Server.Infrastructure.Specifications;

namespace Clinic.Infrastructure.Specifications.PositionRates;

public class PositionRateByIdSpecification : SpecificationBase<PositionRate>
{
    public PositionRateByIdSpecification(ActivityId workId, PositionId sematId, ShiftId shiftId)
    {
        AddCriteria(x => x.WorkId == workId && x.SematId == sematId && x.ShiftId == shiftId);
    }
}