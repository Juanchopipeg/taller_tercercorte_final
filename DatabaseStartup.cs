using Granja.Infrastructure.Data;
using Granja.Services.Dtos;
using Granja.Services.Services;
using Microsoft.EntityFrameworkCore;

namespace Granja.Web;

public static class DatabaseStartup
{
    /// <summary>Aplica las migraciones y crea la granja con los valores de appsettings.json.</summary>
    public static async Task PrepararBaseDeDatosAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<GranjaDbContext>();

        if (!db.Database.GetMigrations().Any())
            throw new InvalidOperationException(
                "No hay migraciones. Genérelas con el comando del README (dotnet ef migrations add Inicial).");

        await db.Database.MigrateAsync();

        var valores = app.Configuration.GetSection("GranjaInicial").Get<GranjaRequest>()
            ?? throw new InvalidOperationException("Falta la sección 'GranjaInicial' en la configuración.");
        await scope.ServiceProvider.GetRequiredService<IGranjaService>().InicializarAsync(valores);
    }
}
