namespace Clinic.Shared.DTOs.Payments;

public record PaymentResponse(Guid Id, Guid StaffId, DateTime Date, decimal Amount, string? Notes);
public record CreatePaymentRequest(Guid StaffId, DateTime Date, decimal Amount, string? Notes);
public record UpdatePaymentRequest(Guid StaffId, DateTime Date, decimal Amount, string? Notes);