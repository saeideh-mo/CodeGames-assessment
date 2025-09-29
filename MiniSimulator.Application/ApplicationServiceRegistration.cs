using Microsoft.Extensions.DependencyInjection;
using MiniSimulator.Application.ServiceContracts;
using MiniSimulator.Application.Services;
using MiniSimulator.Domain.LogicService;
using MiniSimulator.Domain.LogicServiceContract;

namespace MiniSimulator.Application
{
    /// <summary>
    /// Provides extension methods for registering application-level services in an <see cref="IServiceCollection"/>.
    /// </summary>
    public static class ApplicationServiceRegistration
    {
        /// <summary>
        /// Registers application-level services with the dependency injection container.
        /// </summary>
        /// <returns>The updated <see cref="IServiceCollection"/> instance.</returns>
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // Register application services here
            services.AddScoped<IMatchSchedulerService, MatchSchedulerService>();
            services.AddScoped<IMatchSimulatorService, MatchSimulatorService>();
            services.AddScoped<ITeamPositionCalculatorService, TeamPositionCalculatorService>();
            services.AddSingleton<IMatchScheduleGenerator, MatchScheduleGenerator>();
            services.AddSingleton<ITieBreakerService, TieBreakerService>();
            services.AddSingleton<IScoreGenerator, RandomScoreGenerator>();
            return services;
        }

    }
}
