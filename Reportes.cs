using Granja.Domain.Enums;

namespace Granja.Services.Dtos;

public record ReporteVentas(IReadOnlyList<VentaResponse> Ventas, decimal TotalGeneral);

public record LecheDiaria(DateOnly Fecha, decimal LitrosProducidos, decimal LitrosTransformados,
    decimal LitrosNoAprovechados);

public record ProductoDiario(DateOnly Fecha, TipoProducto TipoProducto, decimal Cantidad, decimal LitrosUsados);

public record ProductoTotal(TipoProducto TipoProducto, decimal Producido, decimal Vendido,
    decimal Disponible, decimal Danado);

public record LoteDanadoResponse(int LoteId, TipoProducto TipoProducto, DateOnly FechaProduccion,
    DateOnly FechaVencimiento, decimal CantidadDanada);

public record DanadoPorTipo(TipoProducto TipoProducto, decimal CantidadDanada);

public record ReporteDanado(IReadOnlyList<LoteDanadoResponse> Lotes, IReadOnlyList<DanadoPorTipo> TotalesPorTipo);

public record ProduccionPorVaca(int VacaId, string Nombre, int DiasRegistrados, decimal LitrosTotales,
    decimal PromedioDiario);

public record ReporteVacas(
    decimal PromedioPorVaca,
    IReadOnlyList<ProduccionPorVaca> MayorProduccion,
    IReadOnlyList<ProduccionPorVaca> MenorProduccion,
    IReadOnlyList<ProduccionPorVaca> BajoPromedio,
    IReadOnlyList<ProduccionPorVaca> Detalle);
