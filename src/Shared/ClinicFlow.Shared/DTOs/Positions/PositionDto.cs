namespace Clinic.Shared.DTOs.Positions;

public record PositionResponse(Guid Id, string Name);
public record CreatePositionRequest(string Name);
public record UpdatePositionRequest(string Name);
