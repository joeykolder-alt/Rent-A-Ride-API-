using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RentARide.Application.Common;
using RentARide.Application.Interfaces;
using RentARide.Infrastructure.Data;
using RentARide.Infrastructure.Data.Interceptors;
using RentARide.Infrastructure.Jobs;
using RentARide.Infrastructure.Services;
using Hangfire;
using Hangfire.PostgreSql;

namespace RentARide.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        services.AddScoped<AuditLogInterceptor>();
        services.AddDbContext<ApplicationDbContext>((sp, options) =>
        {
            options.UseNpgsql(connectionString);
            options.AddInterceptors(sp.GetRequiredService<AuditLogInterceptor>());
        });
        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<ApplicationDbContext>());

        services.AddMemoryCache();
        services.AddScoped<ICacheService, CacheService>();

        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));

        services.AddHttpClient(Constants.Nager.HttpClientName, client =>
        {
            client.BaseAddress = new Uri("https://date.nager.at");
            client.DefaultRequestHeaders.Add("Accept", "application/json");
        });

        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IVehicleTypeService, VehicleTypeService>();
        services.AddScoped<IVehicleService, VehicleService>();
        services.AddScoped<IRentalService, RentalService>();
        services.AddScoped<INagerDateService, NagerDateService>();
        services.AddScoped<OverdueRentalsJob>();

        services.AddHangfire(config => config
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UsePostgreSqlStorage(connectionString));
        services.AddHangfireServer();

        return services;
    }
}
