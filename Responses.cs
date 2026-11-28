using Granja.Domain.Enums;

namespace Granja.Services.Dtos;

public class GranjaResponse
{
    public int NumeroVacas { get; set; }
    public decimal LitrosPorVaca { get; set; }
    public List<ParametroResponse> Productos { get; set; } = [];
}

public class ParametroResponse
{
    public TipoProducto TipoProducto { get; set; }
    public decimal LitrosPorUnidad { get; set; }
    public int VidaUtilDias { get; set; }
    public decimal Precio { get; set; }
}

public class VacaResponse
{
    public int Id { get; set; }
    public int Numero { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public bool Activa { get; set; }
}

public class ProduccionResponse
{
    public DateOnly Fecha { get; set; }
    public decimal LitrosProducidos { get; set; }
    public decimal LitrosTransformados { get; set; }
    public decimal LitrosDisponibles { get; set; }
    public List<OrdenoResponse> Ordenos { get; set; } = [];
}

public class OrdenoResponse
{
    public int VacaId { get; set; }
    public decimal Litros { get; set; }
}

public class LoteResponse
{
    public int Id { get; set; }
    public TipoProducto TipoProducto { get; set; }
    public DateOnly FechaProduccion { get; set; }
    public DateOnly FechaVencimiento { get; set; }
    public decimal LitrosUsados { get; set; }
    public decimal CantidadInicial { get; set; }
    public decimal CantidadDisponible { get; set; }
    public decimal CantidadDanada { get; set; }
    public EstadoLote Estado { get; set; }
}

public class VentaResponse
{
    public int Id { get; set; }
    public DateOnly Fecha { get; set; }
    public TipoProducto TipoProducto { get; set; }
    public decimal Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Total { get; set; }
    public List<VentaDetalleResponse> Detalle { get; set; } = [];
}

public class VentaDetalleResponse
{
    public int LoteId { get; set; }
    public DateOnly FechaProduccion { get; set; }
    public decimal Cantidad { get; set; }
}

public class VencimientoResponse
{
    public DateOnly Fecha { get; set; }
    public List<LoteDanadoResponse> Lotes { get; set; } = [];
}
