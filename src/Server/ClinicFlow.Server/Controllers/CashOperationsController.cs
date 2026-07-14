using Clinic.Sdk.Server.Api;
using Clinic.Shared.Abstractions;
using Clinic.Shared.DTOs.CashOperations;
using Clinic.Shared.Routes;
using Microsoft.AspNetCore.Mvc;

namespace Clinic.Server.Controllers;

[ApiController]
public class CashOperationsController : ApiControllerBase
{
    [HttpGet(ApiRoutes.CashOperations.GetList)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await Resolve<ICashOperationService>().GetAllAsync(ct));

    [HttpGet(ApiRoutes.CashOperations.Get)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        => Ok(await Resolve<ICashOperationService>().GetByIdAsync(id, ct));

    [HttpPost(ApiRoutes.CashOperations.Create)]
    public async Task<IActionResult> Create([FromBody] CreateCashOperationRequest request, CancellationToken ct)
    {
        var id = await Resolve<ICashOperationService>().CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id }, id);
    }

    [HttpPut(ApiRoutes.CashOperations.Update)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCashOperationRequest request, CancellationToken ct)
    {
        await Resolve<ICashOperationService>().UpdateAsync(id, request, ct);
        return NoContent();
    }

    [HttpDelete(ApiRoutes.CashOperations.Delete)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await Resolve<ICashOperationService>().DeleteAsync(id, ct);
        return NoContent();
    }
}