using Microsoft.AspNetCore.Identity;

namespace Clinic.Domain.Identity;

public class AppUserLogin : IdentityUserLogin<Guid>
{
    public virtual AppUser User { get; set; } = null!;
}
