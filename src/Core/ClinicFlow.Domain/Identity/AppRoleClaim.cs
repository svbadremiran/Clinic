using Microsoft.AspNetCore.Identity;

namespace Clinic.Domain.Identity;

public class AppRoleClaim : IdentityRoleClaim<Guid>
{
    public virtual AppRole Role { get; set; } = null!;
}
