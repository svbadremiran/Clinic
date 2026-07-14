using System;

namespace Clinic.Shared.DTOs.UserAccounts;

public record GetUserAccountResponse(Guid Id, string Username, string FullName, string? PhoneNumber, string? Email, string Role, bool IsActive);
