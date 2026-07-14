namespace Clinic.Shared.DTOs.Insurances;

public record InsuranceResponse(Guid Id, string Name, string TokenId, bool IsPrimary);
public record CreateInsuranceRequest(string Name, string TokenId, bool IsPrimary);
public record UpdateInsuranceRequest(string Name, string TokenId, bool IsPrimary);
