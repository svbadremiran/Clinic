namespace Clinic.Shared.DTOs.CashOperations;

public record CashOperationResponse(Guid Id, string Date, decimal Amount, int Type, string? User, string? Shift, string? DateShift, int? TypeKasr, int? DebtId, string? Notes, string? Title, int? FactorId);
public record CreateCashOperationRequest(string Date, decimal Amount, int Type, string? User, string? Shift, string? DateShift, int? TypeKasr, int? DebtId, string? Notes, string? Title, int? FactorId);
public record UpdateCashOperationRequest(string Date, decimal Amount, int Type, string? User, string? Shift, string? DateShift, int? TypeKasr, int? DebtId, string? Notes, string? Title, int? FactorId);