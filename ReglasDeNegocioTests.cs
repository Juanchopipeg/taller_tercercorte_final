using Granja.Domain.Enums;
using Granja.Domain.Exceptions;
using Granja.Services.Dtos;
using Granja.Services.Services;
using static Granja.Tests.TestHost;

namespace Granja.Tests;

public class ReglasDeNegocioTests : IAsyncLifetime
{
    private readonly TestHost _app = new();

    public Task InitializeAsync() => _app.InitializeAsync();
    public Task DisposeAsync() => _app.DisposeAsync();

    [Fact]
    public async Task ProduccionDiaria_EsNPorL()
    {
        var produccion = await _app.Producir(1);

        Assert.Equal(150m, produccion.LitrosProducidos);
        Assert.Equal(10, produccion.Ordenos.Count);
    }

    [Fact]
    public async Task Produccion_NoSeRegistraDosVecesEnLaMismaFecha()
    {
        await _app.Producir(1);

        await Assert.ThrowsAsync<ProduccionDuplicadaException>(() => _app.Producir(1));
    }

    [Fact]
    public async Task Transformacion_NoSuperaLaLecheDelDia()
    {
        await _app.Producir(1);
        await _app.Transformar(1, TipoProducto.Queso, 100);

        await Assert.ThrowsAsync<LecheInsuficienteException>(
            () => _app.Transformar(1, TipoProducto.Yogurt, 51));

        Assert.Single(await _app.Inventario(1));
    }

    [Fact]
    public async Task Venta_TomaPrimeroElLoteMasAntiguo()
    {
        await _app.Producir(1);
        await _app.Producir(2);
        // Se registra primero el lote nuevo para que el orden no dependa del Id.
        var nuevo = await _app.Transformar(2, TipoProducto.Queso, 100);
        var antiguo = await _app.Transformar(1, TipoProducto.Queso, 100);

        var venta = await _app.Vender(3, TipoProducto.Queso, 4);

        var detalle = Assert.Single(venta.Detalle);
        Assert.Equal(antiguo.Id, detalle.LoteId);
        Assert.NotEqual(nuevo.Id, detalle.LoteId);
    }

    [Fact]
    public async Task Venta_QueExcedeUnLote_ConsumeElSiguiente()
    {
        await _app.Producir(1);
        await _app.Producir(2);
        var q1 = await _app.Transformar(1, TipoProducto.Queso, 100);
        var q2 = await _app.Transformar(2, TipoProducto.Queso, 150);

        var venta = await _app.Vender(3, TipoProducto.Queso, 12);

        Assert.Collection(venta.Detalle.OrderBy(d => d.FechaProduccion),
            d => { Assert.Equal(q1.Id, d.LoteId); Assert.Equal(10m, d.Cantidad); },
            d => { Assert.Equal(q2.Id, d.LoteId); Assert.Equal(2m, d.Cantidad); });
        Assert.Equal(336000m, venta.Total);
    }

    [Fact]
    public async Task LoteVencido_NuncaSeVende()
    {
        await _app.Producir(1);
        await _app.Producir(10);
        var vencido = await _app.Transformar(1, TipoProducto.Yogurt, 50);
        var vigente = await _app.Transformar(10, TipoProducto.Yogurt, 50);

        var venta = await _app.Vender(17, TipoProducto.Yogurt, 5);

        Assert.Equal(vigente.Id, Assert.Single(venta.Detalle).LoteId);
        var lote = (await _app.Inventario(17)).Single(l => l.Id == vencido.Id);
        Assert.Equal(50m, lote.CantidadDisponible);
        Assert.Equal(EstadoLote.Vencido, lote.Estado);
    }

    [Fact]
    public async Task VentaSinExistencias_NoModificaElInventario()
    {
        await _app.Producir(1);
        await _app.Producir(2);
        await _app.Transformar(1, TipoProducto.Queso, 100);
        await _app.Transformar(2, TipoProducto.Queso, 100);

        await Assert.ThrowsAsync<InventarioInsuficienteException>(
            () => _app.Vender(3, TipoProducto.Queso, 21));

        Assert.All(await _app.Inventario(3), l => Assert.Equal(10m, l.CantidadDisponible));
        var ventas = await _app.Ejecutar<IVentaService, IReadOnlyList<VentaResponse>>(s => s.ListarAsync());
        Assert.Empty(ventas);
    }

    [Fact]
    public async Task ProcesarVencimientos_PasaLoDisponibleADanado()
    {
        await _app.Producir(1);
        await _app.Transformar(1, TipoProducto.Yogurt, 50);

        await _app.Ejecutar<IInventarioService>(s => s.ProcesarVencimientosAsync(Dia(17)));

        var lote = Assert.Single(await _app.Inventario(17));
        Assert.Equal(0m, lote.CantidadDisponible);
        Assert.Equal(50m, lote.CantidadDanada);
        var reporte = await _app.Ejecutar<IReporteService, ReporteDanado>(
            s => s.ProductoDanadoAsync(null, null));
        Assert.Equal(50m, Assert.Single(reporte.TotalesPorTipo).CantidadDanada);
    }
}
