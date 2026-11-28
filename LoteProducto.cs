using Granja.Domain.Enums;
using Granja.Domain.Exceptions;

namespace Granja.Domain.Entities;

public class LoteProducto
{
    private LoteProducto() { }

    public LoteProducto(TipoProducto tipo, DateOnly fechaProduccion, int vidaUtilDias,
        decimal cantidad, decimal litrosUsados)
    {
        if (cantidad <= 0)
            throw new ReglaNegocioException("La cantidad obtenida debe ser mayor que cero.");

        Tipo = tipo;
        FechaProduccion = fechaProduccion;
        FechaVencimiento = fechaProduccion.AddDays(vidaUtilDias);
        CantidadInicial = cantidad;
        CantidadDisponible = cantidad;
        LitrosUsados = litrosUsados;
    }

    public int Id { get; private set; }
    public TipoProducto Tipo { get; private set; }
    public DateOnly FechaProduccion { get; private set; }
    public DateOnly FechaVencimiento { get; private set; }
    public decimal LitrosUsados { get; private set; }
    public decimal CantidadInicial { get; private set; }
    public decimal CantidadDisponible { get; private set; }
    public decimal CantidadDanada { get; private set; }

    public decimal CantidadVendida => CantidadInicial - CantidadDisponible - CantidadDanada;

    public bool EstaVencido(DateOnly fecha) => fecha > FechaVencimiento;

    public bool EsVendible(DateOnly fecha) =>
        CantidadDisponible > 0 && FechaProduccion <= fecha && !EstaVencido(fecha);

    public EstadoLote ObtenerEstado(DateOnly fecha)
    {
        if (CantidadDanada > 0 || (CantidadDisponible > 0 && EstaVencido(fecha)))
            return EstadoLote.Vencido;
        return CantidadDisponible > 0 ? EstadoLote.Disponible : EstadoLote.Agotado;
    }

    public void Descontar(decimal cantidad)
    {
        if (cantidad <= 0 || cantidad > CantidadDisponible)
            throw new InvalidOperationException("Cantidad inválida para el lote.");

        CantidadDisponible -= cantidad;
    }

    public decimal MarcarComoDanado(DateOnly fecha)
    {
        if (!EstaVencido(fecha))
            throw new InvalidOperationException("El lote no está vencido.");

        var perdida = CantidadDisponible;
        CantidadDanada += perdida;
        CantidadDisponible = 0;
        return perdida;
    }
}
