using Clinic.Sdk.Server.Api;
using Clinic.Shared.Abstractions;
using Clinic.Shared.DTOs.InvoiceDetails;
using Clinic.Shared.Routes;
using Microsoft.AspNetCore.Mvc;

namespace Clinic.Server.Controllers;

[ApiController]
public class InvoiceDetailsController : ApiControllerBase
{
    [HttpGet(ApiRoutes.InvoiceDetails.GetByInvoice)]
    public async Task<IActionResult> GetByInvoice(Guid invoiceId, CancellationToken ct)
        => Ok(await Resolve<IInvoiceDetailService>().GetByInvoiceAsync(invoiceId, ct));

    [HttpPost(ApiRoutes.InvoiceDetails.Create)]
    public async Task<IActionResult> Create([FromBody] CreateInvoiceDetailRequest request, CancellationToken ct)
    {
        var id = await Resolve<IInvoiceDetailService>().CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetByInvoice), new { invoiceId = request.InvoiceId }, id);
    }

    [HttpPut(ApiRoutes.InvoiceDetails.Update)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateInvoiceDetailRequest request, CancellationToken ct)
    {
        await Resolve<IInvoiceDetailService>().UpdateAsync(id, request, ct);
        return NoContent();
    }

    [HttpDelete(ApiRoutes.InvoiceDetails.Delete)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await Resolve<IInvoiceDetailService>().DeleteAsync(id, ct);
        return NoContent();
    }
}