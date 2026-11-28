using AutoMapper;
using Granja.Domain.Entities;
using Granja.Services.Dtos;

namespace Granja.Services.Mapping;

public class GranjaProfile : Profile
{
    public GranjaProfile()
    {
        CreateMap<GranjaEntidad, GranjaResponse>()
            .ForMember(d => d.Productos, o => o.MapFrom(s => s.Parametros.OrderBy(p => p.Tipo)));
        CreateMap<ParametroProducto, ParametroResponse>()
            .ForMember(d => d.TipoProducto, o => o.MapFrom(s => s.Tipo));
        CreateMap<Vaca, VacaResponse>();
        CreateMap<ProduccionLeche, ProduccionResponse>();
        CreateMap<OrdenoVaca, OrdenoResponse>();
        CreateMap<LoteProducto, LoteResponse>()
            .ForMember(d => d.TipoProducto, o => o.MapFrom(s => s.Tipo))
            // El estado depende de la fecha de consulta; lo asigna el servicio.
            .ForMember(d => d.Estado, o => o.Ignore());
        CreateMap<Venta, VentaResponse>()
            .ForMember(d => d.TipoProducto, o => o.MapFrom(s => s.Tipo))
            .ForMember(d => d.Detalle, o => o.MapFrom(s => s.Detalles));
        CreateMap<VentaDetalle, VentaDetalleResponse>();
    }
}
