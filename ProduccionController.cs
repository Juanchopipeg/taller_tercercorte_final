using Granja.Services.Dtos;
using Granja.Services.Services;
using Microsoft.AspNetCore.Mvc;

namespace Granja.Web.Controllers;

[ApiController]
[Route("api/produccion")]
[Produces("application/json")]
public class ProduccionController(IProduccionService service) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<ProduccionResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ProduccionResponse>> Registrar(ProduccionRequest request)
    {
        var respuesta = await service.RegistrarAsync(request);
        return CreatedAtAction(nameof(Obtener),
            new { fecha = respuesta.Fecha.ToString("yyyy-MM-dd") }, respuesta);
    }

    [HttpGet("{fecha}")]
    [ProducesResponseType<ProduccionResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProduccionResponse>> Obtener(DateOnly fecha) =>
        Ok(await service.ObtenerAsync(fecha));

    [HttpPost("transformaciones")]
    [ProducesResponseType<LoteResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LoteResponse>> Transformar(TransformacionRequest request) =>
        StatusCode(StatusCodes.Status201Created, await service.TransformarAsync(request));
}
