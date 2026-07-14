using Clinic.Application.Extensions;
using Clinic.Client.Extensions;
using Clinic.Infrastructure.Extensions;
using Clinic.Sdk.Server.Api.Middlewares;
using Clinic.Sdk.Server.Shared.Authorization;
using Clinic.Server.Components;
using Clinic.Server.Middlewares;
using Clinic.Shared.Routes;
using System.Reflection;
using Serilog.Ui.Web.Extensions;


namespace Clinic.Server.Extensions;

public static class WebHostingExtensions
{
    extension(WebApplicationBuilder builder)
    {
        public WebApplication ConfigureServices()
        {
            var configuration = builder.Configuration;

            builder.Services
                .AddClientServerServices()
                .AddServer(configuration)
                .AddApplication(configuration)
                .AddInfrastructure(configuration);

            return builder.Build();
        }
    }

    extension(WebApplication app)
    {
        public WebApplication ConfigurePipeline()
        {
            Assembly[] additionalAssemblies = [typeof(Clinic.Client.Routes).Assembly];

            if (app.Environment.IsDevelopment())
            {
                app.UseWebAssemblyDebugging();
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseMiddleware<ExceptionHandlerMiddleware>();
            app.UseHttpsRedirection();
            app.UseStatusCodePagesWithReExecute(ClientRoutes.General.NotFound);

            app.UseStaticFiles();
            app.UseUploadsStaticFiles();
            app.UseStaticFileCache();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseMiddleware<PathRoleAuthorizationMiddleware>(ClientRoutes.Logs.Base, BuiltinRoles.Administrators);

            app.UseAntiforgery(); 

            app.MapStaticAssets();

            app.MapServiceWorker();

            app.UseSerilogUi();

            app.MapControllers();
            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode()
                .AddInteractiveWebAssemblyRenderMode()
                .AddAdditionalAssemblies(additionalAssemblies);

            return app;
        }

        public WebApplication MapServiceWorker()
        {
            app.MapGet("/service-worker.js", async (HttpContext context, IWebHostEnvironment env) =>
            {
                var filePath = Path.Combine(env.WebRootPath, "service-worker.template.js");
                if (!File.Exists(filePath))
                {
                    return Results.NotFound();
                }

                var content = await File.ReadAllTextAsync(filePath);
                var assemblyPath = typeof(Program).Assembly.Location;
                var buildId = File.GetLastWriteTime(assemblyPath).Ticks.ToString();

                content = content.Replace("const CACHE_NAME = 'Clinic-pwa-cache-v1';", $"const CACHE_NAME = 'Clinic-pwa-cache-{buildId}';");
                content += $"\n// Build ID: {buildId}";

                context.Response.Headers.CacheControl = "no-cache, no-store, must-revalidate";
                return Results.Text(content, "application/javascript");
            });

            return app;
        }
    }
}
