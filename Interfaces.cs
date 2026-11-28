using Granja.Domain.Entities;
using Granja.Domain.Enums;

namespace Granja.Domain.Interfaces;

public interface IClock
{
    DateOnly Today { get; }
}

public interface IUnitOfWork
{
    /// <summary>Guarda todos los cambios pendientes en una sola transacción.</summary>
    Task SaveChangesAsync();
}

public interface IRepository<T> where T : class
{
    Task AgregarAsync(T entidad);
}

public interface IGranjaRepository : IRepository<GranjaEntidad>
{
    /// <summary>Devuelve la granja con sus vacas y parámetros, o null si no existe.</summary>
    Task<GranjaEntidad?> ObtenerAsync();
}

public interface IProduccionRepository : IRepository<ProduccionLeche>
{
    Task<ProduccionLeche?> ObtenerPorFechaAsync(DateOnly fecha);
    Task<IReadOnlyList<ProduccionLeche>> ListarAsync(DateOnly? desde, DateOnly? hasta);
}

public interface ILoteRepository : IRepository<LoteProducto>
{
    /// <summary>Lotes con existencias y no vencidos, del más antiguo al más nuevo (FIFO).</summary>
    Task<IReadOnlyList<LoteProducto>> ObtenerVendiblesAsync(TipoProducto tipo, DateOnly fecha);
    /// <summary>Lotes vencidos a la fecha que todavía tienen existencias.</summary>
    Task<IReadOnlyList<LoteProducto>> ObtenerVencidosConExistenciasAsync(DateOnly fecha);
    Task<IReadOnlyList<LoteProducto>> ListarAsync(TipoProducto? tipo = null);
}

public interface IVentaRepository : IRepository<Venta>
{
    Task<Venta?> ObtenerAsync(int id);
    Task<IReadOnlyList<Venta>> ListarAsync(DateOnly? desde, DateOnly? hasta, TipoProducto? tipo);
}
