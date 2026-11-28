using Granja.Domain.Enums;
using Granja.Services.Dtos;
using Granja.Services.Services;
using Microsoft.AspNetCore.Mvc;

namespace Granja.Web.Controllers;

[ApiController]
[Route("api/inventario")]
[Produces("application/json")]
public class InventarioController(IInventarioService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<LoteResponse>>> Consultar(
        [FromQuery] TipoProducto? tipo, [FromQuery] DateOnly? fecha) =>
        Ok(await service.ConsultarAsync(tipo, fecha));

    [HttpPost("procesar-vencimientos")]
    [ProducesResponseType<VencimientoResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<VencimientoResponse>> ProcesarVencimientos(VencimientoRequest request) =>
        Ok(await service.ProcesarVencimientosAsync(request.Fecha));
}
