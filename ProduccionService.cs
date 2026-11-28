using AutoMapper;
using Granja.Domain.Entities;
using Granja.Domain.Exceptions;
using Granja.Domain.Interfaces;
using Granja.Services.Dtos;
using Granja.Services.Validation;

namespace Granja.Services.Services;

public class ProduccionService(
    IGranjaRepository granjas,
    IProduccionRepository producciones,
    ILoteRepository lotes,
    IUnitOfWork uow,
    IClock clock,
    IMapper mapper) : IProduccionService
{
    public async Task<ProduccionResponse> RegistrarAsync(ProduccionRequest request)
    {
        var fecha = request.Fecha ?? clock.Today;
        var granja = await BuscarGranjaAsync();

        var produccion = await producciones.ObtenerPorFechaAsync(fecha);
        if (produccion is null)
        {
            produccion = new ProduccionLeche(fecha);
            await producciones.AgregarAsync(produccion);
        }

        if (request.Ordenos is null)
        {
            // RN-01: producción diaria = n × l.
            foreach (var vaca in granja.Vacas.Where(v => v.Activa).OrderBy(v => v.Numero))
                produccion.RegistrarOrdeno(vaca, granja.LitrosPorVaca);
        }
        else
        {
            if (request.Ordenos.Count == 0)
                throw new ReglaNegocioException("La lista de ordeños está vacía.");

            foreach (var ordeno in request.Ordenos)
            {
                var vaca = granja.Vacas.FirstOrDefault(v => v.Id == ordeno.VacaId)
                    ?? throw new RecursoNoEncontradoException($"No existe la vaca con id {ordeno.VacaId}.");
                var litros = ordeno.Litros
                    ?? throw new ReglaNegocioException("Debe indicar los litros de cada ordeño.");
                Cantidades.ValidarDecimales(litros);
                produccion.RegistrarOrdeno(vaca, litros);
            }
        }

        await uow.SaveChangesAsync();
        return mapper.Map<ProduccionResponse>(produccion);
    }

    public async Task<ProduccionResponse> ObtenerAsync(DateOnly fecha) =>
        mapper.Map<ProduccionResponse>(await BuscarProduccionAsync(fecha));

    public async Task<LoteResponse> TransformarAsync(TransformacionRequest request)
    {
        var fecha = request.Fecha ?? clock.Today;
        var tipo = request.TipoProducto
            ?? throw new ReglaNegocioException("Debe indicar el tipo de producto.");
        var litros = request.Litros
            ?? throw new ReglaNegocioException("Debe indicar los litros a transformar.");
        Cantidades.ValidarDecimales(litros);

        var parametro = (await BuscarGranjaAsync()).ObtenerParametro(tipo);
        var produccion = await BuscarProduccionAsync(fecha);

        produccion.Transformar(litros);

        // RN-03: cantidad = litros ÷ rendimiento (se trunca a 3 decimales).
        var cantidad = Math.Round(litros / parametro.LitrosPorUnidad, Cantidades.Decimales,
            MidpointRounding.ToZero);
        var lote = new LoteProducto(tipo, fecha, parametro.VidaUtilDias, cantidad, litros);

        await lotes.AgregarAsync(lote);
        await uow.SaveChangesAsync();

        var respuesta = mapper.Map<LoteResponse>(lote);
        respuesta.Estado = lote.ObtenerEstado(fecha);
        return respuesta;
    }

    private async Task<GranjaEntidad> BuscarGranjaAsync() =>
        await granjas.ObtenerAsync()
        ?? throw new RecursoNoEncontradoException("La granja no está configurada.");

    private async Task<ProduccionLeche> BuscarProduccionAsync(DateOnly fecha) =>
        await producciones.ObtenerPorFechaAsync(fecha)
        ?? throw new RecursoNoEncontradoException($"No hay producción registrada el {fecha:yyyy-MM-dd}.");
}
