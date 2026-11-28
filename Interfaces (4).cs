using Granja.Domain.Enums;
using Granja.Services.Dtos;

namespace Granja.Services.Services;

public interface IGranjaService
{
    Task InicializarAsync(GranjaRequest valoresIniciales);
    Task<GranjaResponse> ObtenerAsync();
    Task<GranjaResponse> ActualizarAsync(GranjaRequest request);
    Task<IReadOnlyList<VacaResponse>> ListarVacasAsync();
}

public interface IProduccionService
{
    Task<ProduccionResponse> RegistrarAsync(ProduccionRequest request);
    Task<ProduccionResponse> ObtenerAsync(DateOnly fecha);
    Task<LoteResponse> TransformarAsync(TransformacionRequest request);
}

public interface IInventarioService
{
    Task<IReadOnlyList<LoteResponse>> ConsultarAsync(TipoProducto? tipo, DateOnly? fecha);
    Task<VencimientoResponse> ProcesarVencimientosAsync(DateOnly? fecha);
}

public interface IVentaService
{
    Task<VentaResponse> RegistrarVentaAsync(VentaRequest request);
    Task<VentaResponse> ObtenerAsync(int id);
    Task<IReadOnlyList<VentaResponse>> ListarAsync();
}

public interface IReporteService
{
    Task<ReporteVentas> VentasAsync(DateOnly? desde, DateOnly? hasta, TipoProducto? tipo);
    Task<IReadOnlyList<LecheDiaria>> LecheDiariaAsync(DateOnly? desde, DateOnly? hasta);
    Task<IReadOnlyList<ProductoDiario>> ProductoDiarioAsync(DateOnly? desde, DateOnly? hasta);
    Task<IReadOnlyList<ProductoTotal>> ProductoTotalAsync();
    Task<ReporteDanado> ProductoDanadoAsync(DateOnly? desde, DateOnly? hasta);
    Task<ReporteVacas> VacasAsync(DateOnly? desde, DateOnly? hasta);
}
