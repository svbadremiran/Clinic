using Clinic.Sdk.Server.Api;
using Clinic.Shared.Abstractions;
using Clinic.Shared.DTOs.Insurances;
using Clinic.Shared.Routes;
using Microsoft.AspNetCore.Mvc;

namespace Clinic.Server.Controllers;

[ApiController]
public class InsurancesController : ApiControllerBase
{
    [HttpGet(ApiRoutes.Insurances.GetList)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await Resolve<IInsuranceService>().GetAllAsync(ct));

    [HttpGet(ApiRoutes.Insurances.Get)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        => Ok(await Resolve<IInsuranceService>().GetByIdAsync(id, ct));

    [HttpPost(ApiRoutes.Insurances.Create)]
    public async Task<IActionResult> Create([FromBody] CreateInsuranceRequest request, CancellationToken ct)
    {
        var id = await Resolve<IInsuranceService>().CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id }, id);
    }

    [HttpPut(ApiRoutes.Insurances.Update)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateInsuranceRequest request, CancellationToken ct)
    {
        await Resolve<IInsuranceService>().UpdateAsync(id, request, ct);
        return NoContent();
    }

    [HttpDelete(ApiRoutes.Insurances.Delete)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await Resolve<IInsuranceService>().DeleteAsync(id, ct);
        return NoContent();
    }
}
