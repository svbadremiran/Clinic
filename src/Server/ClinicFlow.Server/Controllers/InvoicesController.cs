using Clinic.Sdk.Server.Api;
using Clinic.Shared.Abstractions;
using Clinic.Shared.DTOs.Invoices;
using Clinic.Shared.Routes;
using Microsoft.AspNetCore.Mvc;

namespace Clinic.Server.Controllers;

[ApiController]
public class InvoicesController : ApiControllerBase
{
    [HttpGet(ApiRoutes.Invoices.GetList)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await Resolve<IInvoiceService>().GetAllAsync(ct));

    [HttpGet(ApiRoutes.Invoices.Get)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        => Ok(await Resolve<IInvoiceService>().GetByIdAsync(id, ct));

    [HttpPost(ApiRoutes.Invoices.Create)]
    public async Task<IActionResult> Create([FromBody] CreateInvoiceRequest request, CancellationToken ct)
    {
        var id = await Resolve<IInvoiceService>().CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id }, id);
    }

    [HttpPut(ApiRoutes.Invoices.Update)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateInvoiceRequest request, CancellationToken ct)
    {
        await Resolve<IInvoiceService>().UpdateAsync(id, request, ct);
        return NoContent();
    }

    [HttpDelete(ApiRoutes.Invoices.Delete)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await Resolve<IInvoiceService>().DeleteAsync(id, ct);
        return NoContent();
    }
}