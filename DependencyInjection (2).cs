using Granja.Services.Mapping;
using Granja.Services.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Granja.Services;

public static class DependencyInjection
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddAutoMapper(config => config.AddProfile<GranjaProfile>());

        services.AddScoped<IGranjaService, GranjaService>();
        services.AddScoped<IProduccionService, ProduccionService>();
        services.AddScoped<IInventarioService, InventarioService>();
        services.AddScoped<IVentaService, VentaService>();
        services.AddScoped<IReporteService, ReporteService>();
        return services;
    }
}
