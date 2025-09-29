using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MiniSimulator.Application.QueryContracts;
using MiniSimulator.Domain.LogicServiceContract;
using MiniSimulator.Infrastructure.Adapter;
using MiniSimulator.Infrastructure.Queries;

namespace MiniSimulator.Infrastructure
{
    /// <summary>
    /// Provides extension methods for registering infrastructure services in an application's dependency injection
    /// container.
    /// </summary>
    public static class InfrastructureServiceRegistration
    {
        /// <summary>
        /// Registers infrastructure services, including database context and query services, into the specified <see
        /// cref="IServiceCollection"/>.
        /// </summary>
        /// <param name="services">The <see cref="IServiceCollection"/> to which the services will be added.</param>
        /// <param name="connectionString">The connection string used to configure the database context.</param>
        /// <returns>The updated <see cref="IServiceCollection"/> instance.</returns>
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<SimulatorDbContext>(options =>
            {
                options.UseSqlServer(connectionString, sqlOptions =>
                {
                    sqlOptions.MigrationsAssembly(typeof(SimulatorDbContext).Assembly.FullName);
                });
            });

            services.AddScoped<ITeamQueries, TeamQueries>();
            services.AddScoped<IMatchQueries, MatchQueries>();
            services.AddScoped<ITeamStatusQueries, TeamStatusQueries>();
            services.AddScoped<IMatchResultQueries, MatchResultQueries>();
            services.AddSingleton<IRandomNumberGenerator, RandomNumberGenerator>();


            return services;
        }
    }
}
