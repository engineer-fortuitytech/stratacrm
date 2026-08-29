using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StrataCrm.Application.Abstractions;
using StrataCrm.Infrastructure.Persistence;

namespace StrataCrm.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddStrataCrmInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("StrataCrm");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Connection string 'StrataCrm' is required.");
        }

        services.AddDbContextFactory<StrataCrmDbContext>(options =>
            options.UseNpgsql(
                connectionString,
                postgres => postgres.MigrationsAssembly(typeof(StrataCrmDbContext).Assembly.FullName)));

        services.AddSingleton<IClock, SystemClock>();
        services.AddScoped<IOutboxMessageDispatcher, LoggingOutboxMessageDispatcher>();
        services.AddSingleton<DatabaseHealthCheck>();

        return services;
    }
}
