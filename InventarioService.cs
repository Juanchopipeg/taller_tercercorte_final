using AutoMapper;
using Granja.Domain.Enums;
using Granja.Domain.Interfaces;
using Granja.Services.Dtos;

namespace Granja.Services.Services;

public class InventarioService(ILoteRepository lotes, IUnitOfWork uow, IClock clock, IMapper mapper)
    : IInventarioService
{
    public async Task<IReadOnlyList<LoteResponse>> ConsultarAsync(TipoProducto? tipo, DateOnly? fecha)
    {
        var corte = fecha ?? clock.Today;
        var encontrados = await lotes.ListarAsync(tipo);

        return encontrados
            .Where(l => l.FechaProduccion <= corte)
            .Select(l =>
            {
                var respuesta = mapper.Map<LoteResponse>(l);
                respuesta.Estado = l.ObtenerEstado(corte);
                return respuesta;
            })
            .ToList();
    }

    public async Task<VencimientoResponse> ProcesarVencimientosAsync(DateOnly? fecha)
    {
        var corte = fecha ?? clock.Today;
        var vencidos = await lotes.ObtenerVencidosConExistenciasAsync(corte);
        var respuesta = new VencimientoResponse { Fecha = corte };

        foreach (var lote in vencidos)
        {
            var perdida = lote.MarcarComoDanado(corte);
            respuesta.Lotes.Add(new LoteDanadoResponse(lote.Id, lote.Tipo, lote.FechaProduccion,
                lote.FechaVencimiento, perdida));
        }

        await uow.SaveChangesAsync();
        return respuesta;
    }
}
