namespace Granja.Domain.Entities;

public class VentaDetalle
{
    private VentaDetalle() { }

    internal VentaDetalle(LoteProducto lote, decimal cantidad)
    {
        LoteId = lote.Id;
        FechaProduccion = lote.FechaProduccion;
        Cantidad = cantidad;
    }

    public int Id { get; private set; }
    public int LoteId { get; private set; }
    public DateOnly FechaProduccion { get; private set; }
    public decimal Cantidad { get; private set; }
}
