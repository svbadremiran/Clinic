using Clinic.Domain.Identity;
using Microsoft.AspNetCore.Identity;

namespace DairyFlow.Domain.Identity;

public class AppUserRole : IdentityUserRole<Guid>
{
    public Guid Id { get; set; } = Guid.CreateVersion7();

    public virtual AppUser User { get; set; } = null!;
    public virtual AppRole Role { get; set; } = null!;
}
