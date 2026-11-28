using AutoMapper;
using Granja.Domain.Enums;
using Granja.Domain.Interfaces;
using Granja.Services.Dtos;
using Granja.Services.Validation;

namespace Granja.Services.Services;

public class ReporteService(
    IProduccionRepository producciones,
    ILoteRepository lotes,
    IVentaRepository ventas,
    IMapper mapper) : IReporteService
{
    public async Task<ReporteVentas> VentasAsync(DateOnly? desde, DateOnly? hasta, TipoProducto? tipo)
    {
        Cantidades.ValidarRango(desde, hasta);
        var encontradas = await ventas.ListarAsync(desde, hasta, tipo);
        return new ReporteVentas(
            mapper.Map<List<VentaResponse>>(encontradas),
            encontradas.Sum(v => v.Total));
    }

    public async Task<IReadOnlyList<LecheDiaria>> LecheDiariaAsync(DateOnly? desde, DateOnly? hasta)
    {
        Cantidades.ValidarRango(desde, hasta);
        var dias = await producciones.ListarAsync(desde, hasta);
        return dias
            .Select(p => new LecheDiaria(p.Fecha, p.LitrosProducidos, p.LitrosTransformados, p.LitrosDisponibles))
            .ToList();
    }

    public async Task<IReadOnlyList<ProductoDiario>> ProductoDiarioAsync(DateOnly? desde, DateOnly? hasta)
    {
        Cantidades.ValidarRango(desde, hasta);
        var todos = await lotes.ListarAsync();
        return todos
            .Where(l => (desde is null || l.FechaProduccion >= desde)
                     && (hasta is null || l.FechaProduccion <= hasta))
            .GroupBy(l => new { l.FechaProduccion, l.Tipo })
            .OrderBy(g => g.Key.FechaProduccion).ThenBy(g => g.Key.Tipo)
            .Select(g => new ProductoDiario(g.Key.FechaProduccion, g.Key.Tipo,
                g.Sum(l => l.CantidadInicial), g.Sum(l => l.LitrosUsados)))
            .ToList();
    }

    public async Task<IReadOnlyList<ProductoTotal>> ProductoTotalAsync()
    {
        var todos = await lotes.ListarAsync();
        return Enum.GetValues<TipoProducto>()
            .Select(tipo =>
            {
                var delTipo = todos.Where(l => l.Tipo == tipo).ToList();
                return new ProductoTotal(tipo,
                    delTipo.Sum(l => l.CantidadInicial),
                    delTipo.Sum(l => l.CantidadVendida),
                    delTipo.Sum(l => l.CantidadDisponible),
                    delTipo.Sum(l => l.CantidadDanada));
            })
            .ToList();
    }

    /// <summary>Lotes dañados cuya fecha de vencimiento está en el rango.</summary>
    public async Task<ReporteDanado> ProductoDanadoAsync(DateOnly? desde, DateOnly? hasta)
    {
        Cantidades.ValidarRango(desde, hasta);
        var danados = (await lotes.ListarAsync())
            .Where(l => l.CantidadDanada > 0
                     && (desde is null || l.FechaVencimiento >= desde)
                     && (hasta is null || l.FechaVencimiento <= hasta))
            .Select(l => new LoteDanadoResponse(l.Id, l.Tipo, l.FechaProduccion,
                l.FechaVencimiento, l.CantidadDanada))
            .ToList();

        var totales = danados
            .GroupBy(l => l.TipoProducto)
            .Select(g => new DanadoPorTipo(g.Key, g.Sum(l => l.CantidadDanada)))
            .ToList();

        return new ReporteDanado(danados, totales);
    }

    /// <summary>
    /// Compara el promedio diario de cada vaca con el promedio de esos promedios.
    /// Si hay empate en el máximo o el mínimo, se devuelven todas las empatadas.
    /// </summary>
    public async Task<ReporteVacas> VacasAsync(DateOnly? desde, DateOnly? hasta)
    {
        Cantidades.ValidarRango(desde, hasta);
        var porVaca = (await producciones.ListarAsync(desde, hasta))
            .SelectMany(p => p.Ordenos)
            .GroupBy(o => o.VacaId)
            .Select(g =>
            {
                var total = g.Sum(o => o.Litros);
                return new ProduccionPorVaca(g.Key, g.First().Vaca?.Nombre ?? string.Empty,
                    g.Count(), total, total / g.Count());
            })
            .OrderBy(v => v.VacaId)
            .ToList();

        if (porVaca.Count == 0)
            return new ReporteVacas(0, [], [], [], []);

        var promedio = porVaca.Average(v => v.PromedioDiario);
        var maximo = porVaca.Max(v => v.PromedioDiario);
        var minimo = porVaca.Min(v => v.PromedioDiario);

        // Se compara con los valores exactos y se redondea solo para mostrar.
        static ProduccionPorVaca Redondear(ProduccionPorVaca v) =>
            v with { PromedioDiario = Math.Round(v.PromedioDiario, 2) };

        return new ReporteVacas(
            Math.Round(promedio, 2),
            porVaca.Where(v => v.PromedioDiario == maximo).Select(Redondear).ToList(),
            porVaca.Where(v => v.PromedioDiario == minimo).Select(Redondear).ToList(),
            porVaca.Where(v => v.PromedioDiario < promedio).Select(Redondear).ToList(),
            porVaca.Select(Redondear).ToList());
    }
}
