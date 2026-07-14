using System.Collections.Generic;

namespace Clinic.Shared.DTOs.UserAccounts;

public record EnableTwoFactorAuthResponse(IEnumerable<string> RecoveryCodes);
