using Granja.Domain.Enums;

namespace Granja.Domain.Entities;

public class Venta
{
    private readonly List<VentaDetalle> _detalles = [];

    private Venta() { }

    public Venta(DateOnly fecha, TipoProducto tipo, decimal precioUnitario)
    {
        Fecha = fecha;
        Tipo = tipo;
        PrecioUnitario = precioUnitario;
    }

    public int Id { get; private set; }
    public DateOnly Fecha { get; private set; }
    public TipoProducto Tipo { get; private set; }
    public decimal Cantidad { get; private set; }
    public decimal PrecioUnitario { get; private set; }
    public decimal Total { get; private set; }
    public IReadOnlyCollection<VentaDetalle> Detalles => _detalles;

    /// <summary>Descuenta del lote y deja la trazabilidad en la venta (RN-09).</summary>
    public void DespacharDesde(LoteProducto lote, decimal cantidad)
    {
        if (lote.Tipo != Tipo || !lote.EsVendible(Fecha))
            throw new InvalidOperationException("El lote no es vendible para esta venta.");

        lote.Descontar(cantidad);
        _detalles.Add(new VentaDetalle(lote, cantidad));
        Cantidad += cantidad;
        Total = Math.Round(Cantidad * PrecioUnitario, 2, MidpointRounding.AwayFromZero);
    }
}
