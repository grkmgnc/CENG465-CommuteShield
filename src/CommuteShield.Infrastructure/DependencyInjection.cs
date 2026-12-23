using CommuteShield.Application.Abstractions;
using CommuteShield.Application.Options;
using CommuteShield.Infrastructure.Persistence;
using CommuteShield.Infrastructure.Time;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CommuteShield.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<ReliabilityOptions>(configuration.GetSection(ReliabilityOptions.SectionName));
        services.Configure<TransferRiskOptions>(configuration.GetSection(TransferRiskOptions.SectionName));
        services.Configure<IncidentOptions>(configuration.GetSection(IncidentOptions.SectionName));
        services.Configure<IngestionOptions>(configuration.GetSection(IngestionOptions.SectionName));
        services.Configure<RabbitMqOptions>(configuration.GetSection(RabbitMqOptions.SectionName));
        services.Configure<RedisOptions>(configuration.GetSection(RedisOptions.SectionName));
        services.Configure<WebhookOptions>(configuration.GetSection(WebhookOptions.SectionName));

        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Host=localhost;Port=5432;Database=commuteshield;Username=postgres;Password=commuteshield_dev_pass";

        services.AddDbContext<CommuteShieldDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql => npgsql.UseNetTopologySuite()));

        services.AddSingleton<IClock, SystemClock>();

        return services;
    }
}
