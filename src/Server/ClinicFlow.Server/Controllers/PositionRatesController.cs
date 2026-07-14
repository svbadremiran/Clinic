using Clinic.Sdk.Server.Api;
using Clinic.Shared.Abstractions;
using Clinic.Shared.DTOs.PositionRates;
using Clinic.Shared.Routes;
using Microsoft.AspNetCore.Mvc;

namespace Clinic.Server.Controllers;

[ApiController]
public class PositionRatesController : ApiControllerBase
{
    [HttpGet(ApiRoutes.PositionRates.Get)]
    public async Task<IActionResult> Get(Guid workId, Guid sematId, Guid shiftId, CancellationToken ct)
    {
        var result = await Resolve<IPositionRateService>().GetAsync(workId, sematId, shiftId, ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost(ApiRoutes.PositionRates.Create)]
    public async Task<IActionResult> Create([FromBody] CreatePositionRateRequest request, CancellationToken ct)
    {
        var id = await Resolve<IPositionRateService>().CreateAsync(request, ct);
        return Ok(id);
    }

    [HttpPut(ApiRoutes.PositionRates.Update)]
    public async Task<IActionResult> Update(Guid workId, Guid sematId, Guid shiftId, [FromBody] UpdatePositionRateRequest request, CancellationToken ct)
    {
        await Resolve<IPositionRateService>().UpdateAsync(workId, sematId, shiftId, request, ct);
        return NoContent();
    }

    [HttpDelete(ApiRoutes.PositionRates.Delete)]
    public async Task<IActionResult> Delete(Guid workId, Guid sematId, Guid shiftId, CancellationToken ct)
    {
        await Resolve<IPositionRateService>().DeleteAsync(workId, sematId, shiftId, ct);
        return NoContent();
    }
}