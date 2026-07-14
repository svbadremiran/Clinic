using DairyFlow.Domain.Identity;
using Microsoft.AspNetCore.Identity;

namespace Clinic.Domain.Identity;

public sealed class AppUser : IdentityUser<Guid>
{
    public string Name { get; private set; } = null!;

    public ICollection<AppUserClaim> Claims { get; set; } = null!;
    public ICollection<AppUserLogin> Logins { get; set; } = null!;
    public ICollection<AppUserToken> Tokens { get; set; } = null!;
    public ICollection<AppUserRole> UserRoles { get; set; } = null!;
    public ICollection<AppUserPasskey> Passkeys { get; set; } = null!;

    public AppUser(string name, string username, string? email = null, string? phoneNumber = null)
    {
        Id = Guid.CreateVersion7();
        Name = name;
        UserName = username;
        Email = email;
        PhoneNumber = phoneNumber;
    }

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
    private AppUser()
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
    {
    }

    public void SetName(string name) => Name = name;
}
