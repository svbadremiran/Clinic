using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Clinic.Infrastructure;
using Clinic.Sdk.Server.Application.Abstractions;
using Clinic.Sdk.Server.Application.Extensions;
using Clinic.Sdk.Server.Application.Services;
using Clinic.Sdk.Shared.Extensions;

namespace Clinic.Application.Extensions;

public static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddApplication(IConfiguration configuration)
        {
            services.AddMapsterMappers();
            services.AddUserContext();
            services.AddScoped<ITransactionContext, TransactionContext<AppDbContext>>();
            services.DiscoverServices();

            return services;
        }
    }
}
