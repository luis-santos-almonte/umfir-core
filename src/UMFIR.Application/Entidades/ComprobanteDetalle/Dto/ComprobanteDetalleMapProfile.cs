using AutoMapper;

namespace UMFIR.Entidades.ComprobanteDetalle.Dto
{
    public class ComprobantesDetallesMapProfile : Profile
    {
        public ComprobantesDetallesMapProfile()
        {
            CreateMap<ComprobantesDetalles, ComprobanteDetalleDto>();
            CreateMap<ComprobanteDetalleDto, ComprobantesDetalles>();
        }
    }
}
