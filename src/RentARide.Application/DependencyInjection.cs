using FluentValidation;
using Mapster;
using Microsoft.Extensions.DependencyInjection;
using RentARide.Application.Mappings;

namespace RentARide.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        TypeAdapterConfig.GlobalSettings.Scan(typeof(VehicleMappingConfig).Assembly);
        services.AddMapster(TypeAdapterConfig.GlobalSettings);
        services.AddValidatorsFromAssemblyContaining<DependencyInjection>();
        return services;
    }
}
