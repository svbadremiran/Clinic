using Microsoft.Extensions.Hosting;

namespace Clinic.Application.Utilities;

public static class HostEnvironmentExtensions
{
    extension(IHostEnvironment environment)
    {
        public string GetStoreIconPath(string storeSlug)
            => Path.Combine(environment.ContentRootPath, "uploads", "icons", "stores", $"logo_{storeSlug}.png");

        public string GetStoreIconDirectory() => Path.Combine(environment.ContentRootPath, "uploads", "icons", "stores");
    }
}