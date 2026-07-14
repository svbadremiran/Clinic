using Clinic.Sdk.Server.Api;
using Clinic.Shared.Abstractions;
using Clinic.Shared.DTOs.Positions;
using Clinic.Shared.Routes;
using Microsoft.AspNetCore.Mvc;

namespace Clinic.Server.Controllers;

[ApiController]
public class PositionsController : ApiControllerBase
{
    [HttpGet(ApiRoutes.Positions.GetList)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await Resolve<IPositionService>().GetAllAsync(ct));

    [HttpGet(ApiRoutes.Positions.Get)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        => Ok(await Resolve<IPositionService>().GetByIdAsync(id, ct));

    [HttpPost(ApiRoutes.Positions.Create)]
    public async Task<IActionResult> Create([FromBody] CreatePositionRequest request, CancellationToken ct)
    {
        var id = await Resolve<IPositionService>().CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id }, id);
    }

    [HttpPut(ApiRoutes.Positions.Update)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePositionRequest request, CancellationToken ct)
    {
        await Resolve<IPositionService>().UpdateAsync(id, request, ct);
        return NoContent();
    }

    [HttpDelete(ApiRoutes.Positions.Delete)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await Resolve<IPositionService>().DeleteAsync(id, ct);
        return NoContent();
    }
}
