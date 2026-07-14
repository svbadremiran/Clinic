namespace Clinic.Shared.DTOs.Shifts;

public record ShiftResponse(Guid Id, string Name, int Hours);
public record CreateShiftRequest(string Name, int Hours);
public record UpdateShiftRequest(string Name, int Hours);
