using AutoMapper;

namespace UMFIR.Entidades.Comprobante.Dto
{
    public class ComprobantesMapProfile : Profile
    {
        public ComprobantesMapProfile()
        {
            CreateMap<Comprobantes, ComprobanteDto>();
            CreateMap<ComprobanteDto, Comprobantes>();
        }
    }
}
