namespace Clinic.Shared.DTOs.Staff;

public record StaffResponse(Guid Id, string FirstName, string LastName, string Title, int MedicalSystemNumber, bool IsActive);
public record CreateStaffRequest(string FirstName, string LastName, string Title, int MedicalSystemNumber);
public record UpdateStaffRequest(string FirstName, string LastName, string Title, int MedicalSystemNumber);
