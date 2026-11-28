using Granja.Domain.Entities;
using Granja.Domain.Enums;
using Granja.Domain.Interfaces;
using Granja.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Granja.Infrastructure.Repositories;

public abstract class Repository<T>(GranjaDbContext context) : IRepository<T> where T : class
{
    protected GranjaDbContext Context { get; } = context;

    public async Task AgregarAsync(T entidad) => await Context.Set<T>().AddAsync(entidad);
}

public class GranjaRepository(GranjaDbContext context)
    : Repository<GranjaEntidad>(context), IGranjaRepository
{
    public Task<GranjaEntidad?> ObtenerAsync() =>
        Context.Granjas
            .Include(g => g.Vacas)
            .Include(g => g.Parametros)
            .AsSplitQuery()
            .OrderBy(g => g.Id)
            .FirstOrDefaultAsync();
}

public class ProduccionRepository(GranjaDbContext context)
    : Repository<ProduccionLeche>(context), IProduccionRepository
{
    private IQueryable<ProduccionLeche> ConDetalle() =>
        Context.Producciones.Include(p => p.Ordenos).ThenInclude(o => o.Vaca);

    public Task<ProduccionLeche?> ObtenerPorFechaAsync(DateOnly fecha) =>
        ConDetalle().FirstOrDefaultAsync(p => p.Fecha == fecha);

    public async Task<IReadOnlyList<ProduccionLeche>> ListarAsync(DateOnly? desde, DateOnly? hasta)
    {
        var consulta = ConDetalle();
        if (desde is not null) consulta = consulta.Where(p => p.Fecha >= desde);
        if (hasta is not null) consulta = consulta.Where(p => p.Fecha <= hasta);
        return await consulta.OrderBy(p => p.Fecha).ToListAsync();
    }
}

public class LoteRepository(GranjaDbContext context)
    : Repository<LoteProducto>(context), ILoteRepository
{
    // SQLite guarda los decimales como texto, por eso las cantidades se filtran en memoria.
    public async Task<IReadOnlyList<LoteProducto>> ObtenerVendiblesAsync(TipoProducto tipo, DateOnly fecha)
    {
        var lotes = await Context.Lotes
            .Where(l => l.Tipo == tipo && l.FechaProduccion <= fecha && l.FechaVencimiento >= fecha)
            .OrderBy(l => l.FechaProduccion).ThenBy(l => l.Id)
            .ToListAsync();

        return lotes.Where(l => l.CantidadDisponible > 0).ToList();
    }

    public async Task<IReadOnlyList<LoteProducto>> ObtenerVencidosConExistenciasAsync(DateOnly fecha)
    {
        var lotes = await Context.Lotes
            .Where(l => l.FechaVencimiento < fecha)
            .OrderBy(l => l.FechaProduccion).ThenBy(l => l.Id)
            .ToListAsync();

        return lotes.Where(l => l.CantidadDisponible > 0).ToList();
    }

    public async Task<IReadOnlyList<LoteProducto>> ListarAsync(TipoProducto? tipo = null)
    {
        IQueryable<LoteProducto> consulta = Context.Lotes;
        if (tipo is not null) consulta = consulta.Where(l => l.Tipo == tipo);
        return await consulta.OrderBy(l => l.FechaProduccion).ThenBy(l => l.Id).ToListAsync();
    }
}

public class VentaRepository(GranjaDbContext context)
    : Repository<Venta>(context), IVentaRepository
{
    private IQueryable<Venta> ConDetalle() => Context.Ventas.Include(v => v.Detalles);

    public Task<Venta?> ObtenerAsync(int id) => ConDetalle().FirstOrDefaultAsync(v => v.Id == id);

    public async Task<IReadOnlyList<Venta>> ListarAsync(DateOnly? desde, DateOnly? hasta, TipoProducto? tipo)
    {
        var consulta = ConDetalle();
        if (desde is not null) consulta = consulta.Where(v => v.Fecha >= desde);
        if (hasta is not null) consulta = consulta.Where(v => v.Fecha <= hasta);
        if (tipo is not null) consulta = consulta.Where(v => v.Tipo == tipo);
        return await consulta.OrderBy(v => v.Fecha).ThenBy(v => v.Id).ToListAsync();
    }
}
