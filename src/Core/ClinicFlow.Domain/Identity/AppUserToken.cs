using Microsoft.AspNetCore.Identity;

namespace Clinic.Domain.Identity;

public class AppUserToken : IdentityUserToken<Guid>
{
    public virtual AppUser User { get; set; } = null!;
}
