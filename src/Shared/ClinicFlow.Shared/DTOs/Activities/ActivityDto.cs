namespace Clinic.Shared.DTOs.Activities;

public record ActivityResponse(Guid Id, string Name, Guid GroupId, string GroupName, decimal? FreePrice, bool HasMaterialCost, string? Abbreviation);
public record CreateActivityRequest(string Name, Guid GroupId, decimal? FreePrice, bool HasMaterialCost, string? Abbreviation);
public record UpdateActivityRequest(string Name, Guid GroupId, decimal? FreePrice, bool HasMaterialCost, string? Abbreviation);