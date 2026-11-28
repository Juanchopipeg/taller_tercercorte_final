using Granja.Services.Dtos;
using Granja.Services.Services;
using Microsoft.AspNetCore.Mvc;

namespace Granja.Web.Controllers;

[ApiController]
[Route("api/ventas")]
[Produces("application/json")]
public class VentasController(IVentaService service) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<VentaResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<VentaResponse>> Registrar(VentaRequest request)
    {
        var venta = await service.RegistrarVentaAsync(request);
        return CreatedAtAction(nameof(Obtener), new { id = venta.Id }, venta);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<VentaResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<VentaResponse>> Obtener(int id) => Ok(await service.ObtenerAsync(id));

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<VentaResponse>>> Listar() => Ok(await service.ListarAsync());
}
