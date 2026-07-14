using Clinic.Sdk.Shared.Attributes;
using Clinic.Shared.Abstractions;

namespace Clinic.Server.Services;

[ScopedService]
public class StoreContext(IHttpContextAccessor httpContextAccessor) : IStoreContext
{
    private const string CookieName = "ActiveStoreId";

    public Guid? GetStoreId()
    {
        var httpContext = httpContextAccessor.HttpContext;
        if (httpContext is null)
            return null;

        var cookieValue = httpContext.Request.Cookies[CookieName];
        if (Guid.TryParse(cookieValue, out var storeId))
            return storeId;

        return null;
    }

    public void SetStoreId(Guid? storeId)
    {
        var httpContext = httpContextAccessor.HttpContext;
        if (httpContext is null)
            return;

        if (storeId.HasValue)
        {
            httpContext.Response.Cookies.Append(CookieName, storeId.Value.ToString(), new CookieOptions
            {
                HttpOnly = false, // Allow client-side Blazor WASM to inspect if needed
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddYears(1)
            });
        }
        else
        {
            httpContext.Response.Cookies.Delete(CookieName);
        }
    }
}
