using Microsoft.Extensions.FileProviders;

namespace Clinic.Server.Middlewares;

public static class StaticFileMiddlewareExtensions
{
    /// <summary>
    /// Ensures the uploads directory exists and registers it as a static files provider at the specified request path.
    /// </summary>
    public static WebApplication UseUploadsStaticFiles(this WebApplication app, string uploadsFolderName = "uploads", string requestPath = "/uploads")
    {
        var uploadsPath = Path.Combine(app.Environment.ContentRootPath, uploadsFolderName);
        if (!Directory.Exists(uploadsPath))
        {
            Directory.CreateDirectory(uploadsPath);
        }

        app.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = new PhysicalFileProvider(uploadsPath),
            RequestPath = requestPath
        });

        return app;
    }
}