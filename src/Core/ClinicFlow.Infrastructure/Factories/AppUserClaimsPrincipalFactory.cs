using Clinic.Domain.Identity;
using Clinic.Domain.StoreAggregate;
using Clinic.Shared.Abstractions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Security.Claims;

namespace Clinic.Infrastructure.Factories;

public class AppUserClaimsPrincipalFactory(
    UserManager<AppUser> userManager, 
    RoleManager<AppRole> roleManager, 
    IOptions<IdentityOptions> optionsAccessor,
    IStoreContext storeContext,
    AppDbContext dbContext)
    : UserClaimsPrincipalFactory<AppUser, AppRole>(userManager, roleManager, optionsAccessor)
{
    public override async Task<ClaimsPrincipal> CreateAsync(AppUser user)
    {
        var principal = await base.CreateAsync(user);

        if (principal.Identity is ClaimsIdentity identity)
        {
            if (!principal.HasClaim(c => c.Type == ClaimTypes.GivenName))
            {
                identity.AddClaim(new Claim(ClaimTypes.GivenName, user.Name));
            }

            // 1. Clear default role claims to prevent leakage of store-scoped roles from other tenants
            var defaultRoleClaims = identity.Claims.Where(c => c.Type == ClaimTypes.Role).ToList();
            foreach (var claim in defaultRoleClaims)
            {
                identity.RemoveClaim(claim);
            }

            // 2. Fetch the user's role assignments with their respective store context
            var userRoles = await dbContext.UserRoles
                .Where(ur => ur.UserId == user.Id)
                .Select(ur => new { ur.StoreId, RoleName = ur.Role.Name })
                .ToListAsync();

            // 3. Inject Global Roles (e.g. Administrators)
            var globalRoles = userRoles.Where(ur => ur.StoreId == null).Select(ur => ur.RoleName);
            foreach (var roleName in globalRoles)
            {
                if (roleName is not null)
                {
                    identity.AddClaim(new Claim(ClaimTypes.Role, roleName));
                }
            }

            // 4. Inject Active Store Roles
            var storeId = storeContext.GetStoreId();
            if (!storeId.HasValue)
            {
                var firstStoreRole = userRoles.FirstOrDefault(ur => ur.StoreId != null);
                if (firstStoreRole?.StoreId != null)
                {
                    storeId = firstStoreRole.StoreId.Value.Value;
                }
            }

            if (storeId.HasValue)
            {
                identity.AddClaim(new Claim("StoreId", storeId.Value.ToString()));

                var storeRoles = userRoles
                    .Where(ur => ur.StoreId == new StoreId(storeId.Value))
                    .Select(ur => ur.RoleName);

                foreach (var roleName in storeRoles)
                {
                    if (roleName is not null)
                    {
                        identity.AddClaim(new Claim(ClaimTypes.Role, roleName));
                    }
                }
            }
        }

        return principal;
    }
}
