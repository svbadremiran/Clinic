using Blazored.LocalStorage;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Clinic.Client.Common;
using Clinic.Client.Services;
using Clinic.Sdk.Server.Shared.Authorization;
using Clinic.Sdk.Shared.Extensions;
using Clinic.Sdk.Shared.Utilities;
using MudBlazor.Services;
using Cropper.Blazor.Extensions;

namespace Clinic.Client.Extensions;

public static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddClient(IWebAssemblyHostEnvironment environment)
        {
            services.InitializeDefaultCulture()
                .AddClientServerServices()
                .DiscoverServices()
                .AddAuthServices()
                .AddHttpClientService(environment, new TimeSpan(0, 10, 0))
                .AddJsonOptions();

            return services;
        }

        public IServiceCollection AddClientServerServices()
        {
            services.AddBlazoredLocalStorage();
            services.AddCropper();

            services.AddMudServices(config =>
            {
                config.SnackbarConfiguration.PositionClass = MudBlazor.Defaults.Classes.Position.BottomLeft;
                config.SnackbarConfiguration.HideTransitionDuration = 1500;
                config.PopoverOptions.Duration = TimeSpan.FromMilliseconds(500);
            });

            services.AddScoped<ThemeService>();
            services.AddScoped<WebAuthnService>();

            return services;
        }

        public IServiceCollection AddHttpClientService(IWebAssemblyHostEnvironment environment, TimeSpan timeOut)
        {
            var baseAddress = environment.BaseAddress;
            services.AddScoped(sp =>
            {
                var client = new HttpClient { BaseAddress = new Uri(baseAddress) };
                client.Timeout = timeOut;
                return client;
            });

            return services;
        }

        public IServiceCollection AddJsonOptions()
        {
            var jsonOptions = JsonOptionHelpers.GetJsonOptions();
            services.AddSingleton(jsonOptions);

            return services;
        }

        public IServiceCollection AddAuthServices()
        {
            services.AddSingleton<IAuthorizationPolicyProvider, AuthorizationPolicyProvider>();
            services.AddAuthorizationCore();
            services.AddCascadingAuthenticationState();
            services.AddScoped<AuthenticationStateProvider, PersistentAuthenticationStateProvider>();

            return services;
        }
    }
}
