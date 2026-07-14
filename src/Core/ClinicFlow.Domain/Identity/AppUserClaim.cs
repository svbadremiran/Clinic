using Microsoft.AspNetCore.Identity;

namespace Clinic.Domain.Identity;

public class AppUserClaim : IdentityUserClaim<Guid>
{
    public virtual AppUser User { get; set; } = null!;
}
