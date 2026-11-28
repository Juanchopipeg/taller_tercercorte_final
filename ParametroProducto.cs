using Granja.Domain.Enums;
using Granja.Domain.Exceptions;

namespace Granja.Domain.Entities;

public class ParametroProducto
{
    private ParametroProducto() { }

    internal ParametroProducto(TipoProducto tipo, decimal litrosPorUnidad, int vidaUtilDias, decimal precio)
    {
        Tipo = tipo;
        Actualizar(litrosPorUnidad, vidaUtilDias, precio);
    }

    public int Id { get; private set; }
    public TipoProducto Tipo { get; private set; }
    /// <summary>Rendimiento: litros de leche por unidad de producto (kg o L).</summary>
    public decimal LitrosPorUnidad { get; private set; }
    public int VidaUtilDias { get; private set; }
    public decimal Precio { get; private set; }

    internal void Actualizar(decimal litrosPorUnidad, int vidaUtilDias, decimal precio)
    {
        if (litrosPorUnidad <= 0 || vidaUtilDias <= 0 || precio <= 0)
            throw new ReglaNegocioException("Rendimiento, vida útil y precio deben ser mayores que cero.");

        LitrosPorUnidad = litrosPorUnidad;
        VidaUtilDias = vidaUtilDias;
        Precio = precio;
    }
}
