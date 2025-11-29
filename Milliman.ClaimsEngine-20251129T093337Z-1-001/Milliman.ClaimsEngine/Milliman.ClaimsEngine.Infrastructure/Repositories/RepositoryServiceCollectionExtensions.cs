using Microsoft.Extensions.DependencyInjection;
// removed: using Milliman.ClaimsEngine.Infrastructure.Migrations;
using Milliman.ClaimsEngine.Infrastructure.Repositories.Implementation;
using Milliman.ClaimsEngine.Infrastructure.Repositories.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milliman.ClaimsEngine.Infrastructure.Repositories
{
    public static class RepositoryServiceCollectionExtensions
    {
        public static IServiceCollection AddInfrastructureRepositories(this IServiceCollection services)
        {
            services.AddScoped<IClientRepository, ClientRepository>();

            services.AddScoped<IClaimRepository, ClaimRepository>();

            services.AddScoped<IProviderRepository, ProviderRepository>();
            services.AddScoped<ITariffRepository, TariffRepository>();
            // register other repos here...
            return services;
        }
    }
}
