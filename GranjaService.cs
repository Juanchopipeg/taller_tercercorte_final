using AutoMapper;
using Granja.Domain.Exceptions;
using Granja.Domain.Interfaces;
using Granja.Services.Dtos;

namespace Granja.Services.Services;

public class GranjaService(IGranjaRepository granjas, IUnitOfWork uow, IMapper mapper) : IGranjaService
{
    public async Task InicializarAsync(GranjaRequest valoresIniciales)
    {
        if (await granjas.ObtenerAsync() is not null) return;

        var granja = new GranjaEntidad();
        Aplicar(granja, valoresIniciales);
        await granjas.AgregarAsync(granja);
        await uow.SaveChangesAsync();
    }

    public async Task<GranjaResponse> ObtenerAsync() =>
        mapper.Map<GranjaResponse>(await BuscarAsync());

    public async Task<GranjaResponse> ActualizarAsync(GranjaRequest request)
    {
        var granja = await BuscarAsync();
        Aplicar(granja, request);
        await uow.SaveChangesAsync();
        return mapper.Map<GranjaResponse>(granja);
    }

    public async Task<IReadOnlyList<VacaResponse>> ListarVacasAsync()
    {
        var granja = await BuscarAsync();
        return mapper.Map<List<VacaResponse>>(granja.Vacas.OrderBy(v => v.Numero));
    }

    private async Task<GranjaEntidad> BuscarAsync() =>
        await granjas.ObtenerAsync()
        ?? throw new RecursoNoEncontradoException("La granja no está configurada.");

    private static void Aplicar(GranjaEntidad granja, GranjaRequest request)
    {
        if (request.NumeroVacas is null || request.LitrosPorVaca is null)
            throw new ReglaNegocioException("Debe indicar el número de vacas y los litros por vaca.");

        granja.Configurar(request.NumeroVacas.Value, request.LitrosPorVaca.Value);

        foreach (var p in request.Productos)
        {
            if (p.TipoProducto is null || p.LitrosPorUnidad is null || p.VidaUtilDias is null || p.Precio is null)
                throw new ReglaNegocioException("Los parámetros de producto están incompletos.");

            granja.ConfigurarProducto(p.TipoProducto.Value, p.LitrosPorUnidad.Value,
                p.VidaUtilDias.Value, p.Precio.Value);
        }
    }
}
