using Granja.Domain.Enums;
using Granja.Services.Dtos;
using Granja.Services.Services;
using Microsoft.AspNetCore.Mvc;

namespace Granja.Web.Controllers;

[ApiController]
[Route("api/reportes")]
[Produces("application/json")]
public class ReportesController(IReporteService service) : ControllerBase
{
    [HttpGet("ventas")]
    public async Task<ActionResult<ReporteVentas>> Ventas(
        [FromQuery] DateOnly? desde, [FromQuery] DateOnly? hasta, [FromQuery] TipoProducto? tipo) =>
        Ok(await service.VentasAsync(desde, hasta, tipo));

    [HttpGet("leche-diaria")]
    public async Task<ActionResult<IReadOnlyList<LecheDiaria>>> LecheDiaria(
        [FromQuery] DateOnly? desde, [FromQuery] DateOnly? hasta) =>
        Ok(await service.LecheDiariaAsync(desde, hasta));

    [HttpGet("producto-diario")]
    public async Task<ActionResult<IReadOnlyList<ProductoDiario>>> ProductoDiario(
        [FromQuery] DateOnly? desde, [FromQuery] DateOnly? hasta) =>
        Ok(await service.ProductoDiarioAsync(desde, hasta));

    [HttpGet("producto-total")]
    public async Task<ActionResult<IReadOnlyList<ProductoTotal>>> ProductoTotal() =>
        Ok(await service.ProductoTotalAsync());

    [HttpGet("producto-danado")]
    public async Task<ActionResult<ReporteDanado>> ProductoDanado(
        [FromQuery] DateOnly? desde, [FromQuery] DateOnly? hasta) =>
        Ok(await service.ProductoDanadoAsync(desde, hasta));

    [HttpGet("vacas")]
    public async Task<ActionResult<ReporteVacas>> Vacas(
        [FromQuery] DateOnly? desde, [FromQuery] DateOnly? hasta) =>
        Ok(await service.VacasAsync(desde, hasta));
}
