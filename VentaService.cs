using AutoMapper;
using Granja.Domain.Entities;
using Granja.Domain.Exceptions;
using Granja.Domain.Interfaces;
using Granja.Services.Dtos;
using Granja.Services.Validation;

namespace Granja.Services.Services;

public class VentaService(
    IGranjaRepository granjas,
    ILoteRepository lotes,
    IVentaRepository ventas,
    IUnitOfWork uow,
    IClock clock,
    IMapper mapper) : IVentaService
{
    public async Task<VentaResponse> RegistrarVentaAsync(VentaRequest request)
    {
        var tipo = request.TipoProducto
            ?? throw new ReglaNegocioException("Debe indicar el tipo de producto.");
        var cantidad = request.Cantidad ?? 0;
        if (cantidad <= 0)
            throw new ReglaNegocioException("La cantidad debe ser mayor que cero.");
        Cantidades.ValidarDecimales(cantidad);

        // 1. Fecha de la venta.
        var fecha = request.Fecha ?? clock.Today;

        var granja = await granjas.ObtenerAsync()
            ?? throw new RecursoNoEncontradoException("La granja no está configurada.");
        var precio = granja.ObtenerParametro(tipo).Precio;

        // 2. Lotes vendibles, del más antiguo al más nuevo.
        var vendibles = await lotes.ObtenerVendiblesAsync(tipo, fecha);

        // 3. Atomicidad (RN-07): se valida todo antes de modificar algo.
        var existencias = vendibles.Sum(l => l.CantidadDisponible);
        if (existencias < cantidad)
            throw new InventarioInsuficienteException(tipo, cantidad, existencias);

        // 4. Descuento FIFO (RN-06).
        var venta = new Venta(fecha, tipo, precio);
        var restante = cantidad;
        foreach (var lote in vendibles)
        {
            if (restante == 0) break;
            var tomar = Math.Min(lote.CantidadDisponible, restante);
            venta.DespacharDesde(lote, tomar);
            restante -= tomar;
        }

        // 5. Venta y lotes se guardan en una sola transacción.
        await ventas.AgregarAsync(venta);
        await uow.SaveChangesAsync();
        return mapper.Map<VentaResponse>(venta);
    }

    public async Task<VentaResponse> ObtenerAsync(int id)
    {
        var venta = await ventas.ObtenerAsync(id)
            ?? throw new RecursoNoEncontradoException($"No existe la venta {id}.");
        return mapper.Map<VentaResponse>(venta);
    }

    public async Task<IReadOnlyList<VentaResponse>> ListarAsync() =>
        mapper.Map<List<VentaResponse>>(await ventas.ListarAsync(null, null, null));
}
