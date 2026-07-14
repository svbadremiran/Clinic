namespace Clinic.Shared.DTOs.PositionRates;

public record PositionRateResponse(Guid WorkId, Guid SematId, Guid ShiftId, int Percentage, int ReferralCondition, int FixedAmount);
public record CreatePositionRateRequest(Guid WorkId, Guid SematId, Guid ShiftId, int Percentage, int ReferralCondition, int FixedAmount);
public record UpdatePositionRateRequest(Guid WorkId, Guid SematId, Guid ShiftId, int Percentage, int ReferralCondition, int FixedAmount);