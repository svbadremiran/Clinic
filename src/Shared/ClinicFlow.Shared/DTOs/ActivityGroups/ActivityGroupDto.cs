namespace Clinic.Shared.DTOs.ActivityGroups;

public record ActivityGroupResponse(Guid Id, string Name);
public record CreateActivityGroupRequest(string Name);
public record UpdateActivityGroupRequest(string Name);