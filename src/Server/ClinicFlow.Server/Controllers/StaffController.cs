using Clinic.Sdk.Server.Api;
using Clinic.Shared.Abstractions;
using Clinic.Shared.DTOs.Staff;
using Clinic.Shared.Routes;
using Microsoft.AspNetCore.Mvc;

namespace Clinic.Server.Controllers;

[ApiController]
public class StaffController : ApiControllerBase
{
    [HttpGet(ApiRoutes.Staff.GetList)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await Resolve<IStaffService>().GetAllAsync(ct));

    [HttpGet(ApiRoutes.Staff.Get)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        => Ok(await Resolve<IStaffService>().GetByIdAsync(id, ct));

    [HttpPost(ApiRoutes.Staff.Create)]
    public async Task<IActionResult> Create([FromBody] CreateStaffRequest request, CancellationToken ct)
    {
        var id = await Resolve<IStaffService>().CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id }, id);
    }

    [HttpPut(ApiRoutes.Staff.Update)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateStaffRequest request, CancellationToken ct)
    {
        await Resolve<IStaffService>().UpdateAsync(id, request, ct);
        return NoContent();
    }

    [HttpDelete(ApiRoutes.Staff.Delete)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await Resolve<IStaffService>().DeleteAsync(id, ct);
        return NoContent();
    }
}
