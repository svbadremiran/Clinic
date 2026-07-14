using Clinic.Sdk.Server.Api;
using Clinic.Shared.Abstractions;
using Clinic.Shared.DTOs.Payments;
using Clinic.Shared.Routes;
using Microsoft.AspNetCore.Mvc;

namespace Clinic.Server.Controllers;

[ApiController]
public class PaymentsController : ApiControllerBase
{
    [HttpGet(ApiRoutes.Payments.GetList)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await Resolve<IPaymentService>().GetAllAsync(ct));

    [HttpGet(ApiRoutes.Payments.Get)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        => Ok(await Resolve<IPaymentService>().GetByIdAsync(id, ct));

    [HttpGet(ApiRoutes.Payments.GetByStaff)]
    public async Task<IActionResult> GetByStaff(Guid staffId, CancellationToken ct)
        => Ok(await Resolve<IPaymentService>().GetByStaffAsync(staffId, ct));

    [HttpPost(ApiRoutes.Payments.Create)]
    public async Task<IActionResult> Create([FromBody] CreatePaymentRequest request, CancellationToken ct)
    {
        var id = await Resolve<IPaymentService>().CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id }, id);
    }

    [HttpPut(ApiRoutes.Payments.Update)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePaymentRequest request, CancellationToken ct)
    {
        await Resolve<IPaymentService>().UpdateAsync(id, request, ct);
        return NoContent();
    }

    [HttpDelete(ApiRoutes.Payments.Delete)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await Resolve<IPaymentService>().DeleteAsync(id, ct);
        return NoContent();
    }
}