using Clinic.Sdk.Server.Api;
using Clinic.Shared.Abstractions;
using Clinic.Shared.DTOs.ActivityGroups;
using Clinic.Shared.Routes;
using Microsoft.AspNetCore.Mvc;

namespace Clinic.Server.Controllers;

[ApiController]
public class ActivityGroupsController : ApiControllerBase
{
    [HttpGet(ApiRoutes.ActivityGroups.GetList)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await Resolve<IActivityGroupService>().GetAllAsync(ct));

    [HttpGet(ApiRoutes.ActivityGroups.Get)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        => Ok(await Resolve<IActivityGroupService>().GetByIdAsync(id, ct));

    [HttpPost(ApiRoutes.ActivityGroups.Create)]
    public async Task<IActionResult> Create([FromBody] CreateActivityGroupRequest request, CancellationToken ct)
    {
        var id = await Resolve<IActivityGroupService>().CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id }, id);
    }

    [HttpPut(ApiRoutes.ActivityGroups.Update)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateActivityGroupRequest request, CancellationToken ct)
    {
        await Resolve<IActivityGroupService>().UpdateAsync(id, request, ct);
        return NoContent();
    }

    [HttpDelete(ApiRoutes.ActivityGroups.Delete)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await Resolve<IActivityGroupService>().DeleteAsync(id, ct);
        return NoContent();
    }
}
