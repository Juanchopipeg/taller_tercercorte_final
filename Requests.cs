using System.ComponentModel.DataAnnotations;
using Granja.Domain.Enums;

namespace Granja.Services.Dtos;

public class GranjaRequest
{
    [Required, Range(1, 10000)]
    public int? NumeroVacas { get; set; }

    [Required, Range(0.001, 1000)]
    public decimal? LitrosPorVaca { get; set; }

    [Required]
    public List<ParametroRequest> Productos { get; set; } = [];
}

public class ParametroRequest
{
    [Required, EnumDataType(typeof(TipoProducto))]
    public TipoProducto? TipoProducto { get; set; }

    [Required, Range(0.001, 1000000)]
    public decimal? LitrosPorUnidad { get; set; }

    [Required, Range(1, 3650)]
    public int? VidaUtilDias { get; set; }

    [Required, Range(0.01, 1000000000)]
    public decimal? Precio { get; set; }
}

public class ProduccionRequest
{
    public DateOnly? Fecha { get; set; }

    /// <summary>Opcional. Si se omite, todas las vacas activas producen los litros configurados.</summary>
    public List<OrdenoRequest>? Ordenos { get; set; }
}

public class OrdenoRequest
{
    [Required, Range(1, int.MaxValue)]
    public int? VacaId { get; set; }

    [Required, Range(0.001, 1000)]
    public decimal? Litros { get; set; }
}

public class TransformacionRequest
{
    public DateOnly? Fecha { get; set; }

    [Required, EnumDataType(typeof(TipoProducto))]
    public TipoProducto? TipoProducto { get; set; }

    [Required, Range(0.001, 100000000)]
    public decimal? Litros { get; set; }
}

public class VentaRequest
{
    [Required, EnumDataType(typeof(TipoProducto))]
    public TipoProducto? TipoProducto { get; set; }

    [Required, Range(0.001, 100000000)]
    public decimal? Cantidad { get; set; }

    public DateOnly? Fecha { get; set; }
}

public class VencimientoRequest
{
    public DateOnly? Fecha { get; set; }
}
