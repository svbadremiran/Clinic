using DairyFlow.Domain.Identity;
using Microsoft.AspNetCore.Identity;

namespace Clinic.Domain.Identity;

public class AppRole : IdentityRole<Guid>
{
    public ICollection<AppUserRole>? UserRoles { get; set; }
    public virtual ICollection<AppRoleClaim> Claims { get; set; } = null!;

    public AppRole(string roleName) : base(roleName)
    {
        Id = Guid.CreateVersion7();
    }

    private AppRole()
    {
    }
}
