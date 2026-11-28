using Granja.Domain.Enums;
using Granja.Domain.Interfaces;
using Granja.Infrastructure;
using Granja.Infrastructure.Data;
using Granja.Services;
using Granja.Services.Dtos;
using Granja.Services.Services;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;

namespace Granja.Tests;

public class FakeClock : IClock
{
    public DateOnly Today { get; set; } = new(2026, 12, 1);
}

/// <summary>Aplicación real (servicios + repositorios) sobre una base SQLite en memoria.</summary>
public sealed class TestHost : IAsyncLifetime
{
    private SqliteConnection _conexion = null!;
    private ServiceProvider _provider = null!;

    public static DateOnly Dia(int dia) => new(2026, 12, dia);

    public async Task InitializeAsync()
    {
        var cadena = $"Data Source=file:granja-{Guid.NewGuid():N}?mode=memory&cache=shared";
        // La base en memoria existe mientras haya una conexión abierta.
        _conexion = new SqliteConnection(cadena);
        await _conexion.OpenAsync();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddInfrastructure(cadena);
        services.AddServices();
        services.AddSingleton<IClock>(new FakeClock());
        _provider = services.BuildServiceProvider();

        await Ejecutar<GranjaDbContext, bool>(db => db.Database.EnsureCreatedAsync());
        await Ejecutar<IGranjaService>(s => s.InicializarAsync(Configuracion(10, 15)));
    }

    public async Task DisposeAsync()
    {
        await _provider.DisposeAsync();
        await _conexion.DisposeAsync();
    }

    public IServiceScope CrearScope() => _provider.CreateScope();

    // Cada llamada usa un scope nuevo, igual que una petición HTTP.
    public async Task<TResult> Ejecutar<TService, TResult>(Func<TService, Task<TResult>> accion)
        where TService : notnull
    {
        using var scope = CrearScope();
        return await accion(scope.ServiceProvider.GetRequiredService<TService>());
    }

    public async Task Ejecutar<TService>(Func<TService, Task> accion) where TService : notnull
    {
        using var scope = CrearScope();
        await accion(scope.ServiceProvider.GetRequiredService<TService>());
    }

    public static GranjaRequest Configuracion(int vacas, decimal litros) => new()
    {
        NumeroVacas = vacas,
        LitrosPorVaca = litros,
        Productos =
        [
            new() { TipoProducto = TipoProducto.Queso, LitrosPorUnidad = 10, VidaUtilDias = 30, Precio = 28000 },
            new() { TipoProducto = TipoProducto.Yogurt, LitrosPorUnidad = 1, VidaUtilDias = 15, Precio = 9000 }
        ]
    };

    public Task<ProduccionResponse> Producir(int dia) =>
        Ejecutar<IProduccionService, ProduccionResponse>(
            s => s.RegistrarAsync(new ProduccionRequest { Fecha = Dia(dia) }));

    public Task<LoteResponse> Transformar(int dia, TipoProducto tipo, decimal litros) =>
        Ejecutar<IProduccionService, LoteResponse>(s => s.TransformarAsync(
            new TransformacionRequest { Fecha = Dia(dia), TipoProducto = tipo, Litros = litros }));

    public Task<VentaResponse> Vender(int dia, TipoProducto tipo, decimal cantidad) =>
        Ejecutar<IVentaService, VentaResponse>(s => s.RegistrarVentaAsync(
            new VentaRequest { Fecha = Dia(dia), TipoProducto = tipo, Cantidad = cantidad }));

    public Task<IReadOnlyList<LoteResponse>> Inventario(int dia) =>
        Ejecutar<IInventarioService, IReadOnlyList<LoteResponse>>(s => s.ConsultarAsync(null, Dia(dia)));
}
