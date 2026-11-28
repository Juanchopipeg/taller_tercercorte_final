using Granja.Services.Dtos;
using Granja.Services.Services;
using Microsoft.AspNetCore.Mvc;

namespace Granja.Web.Controllers;

[ApiController]
[Route("api/granja")]
[Produces("application/json")]
public class GranjaController(IGranjaService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<GranjaResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<GranjaResponse>> Obtener() => Ok(await service.ObtenerAsync());

    [HttpPut]
    [ProducesResponseType<GranjaResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<GranjaResponse>> Actualizar(GranjaRequest request) =>
        Ok(await service.ActualizarAsync(request));

    [HttpGet("vacas")]
    public async Task<ActionResult<IReadOnlyList<VacaResponse>>> ListarVacas() =>
        Ok(await service.ListarVacasAsync());
}
