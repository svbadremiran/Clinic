namespace Clinic.Shared.DTOs.InvoiceDetails;

public record InvoiceDetailResponse(Guid Id, Guid InvoiceId, Guid StaffId, decimal Amount, Guid PositionId);
public record CreateInvoiceDetailRequest(Guid InvoiceId, Guid StaffId, decimal Amount, Guid PositionId);
public record UpdateInvoiceDetailRequest(Guid InvoiceId, Guid StaffId, decimal Amount, Guid PositionId);