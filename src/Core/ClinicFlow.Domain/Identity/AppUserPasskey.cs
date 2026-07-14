using Microsoft.AspNetCore.Identity;

namespace Clinic.Domain.Identity;

public class AppUserPasskey : IdentityUserPasskey<Guid>
{
    public virtual AppUser User { get; set; } = null!;
}
