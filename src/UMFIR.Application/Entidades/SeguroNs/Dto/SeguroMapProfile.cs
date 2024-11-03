using AutoMapper;

namespace UMFIR.Entidades.SeguroNs.Dto
{
    public class SeguroMapProfile : Profile
    {
        public SeguroMapProfile()
        {
            CreateMap<Seguros, SeguroDto>();
            CreateMap<SeguroDto, Seguros>();
        }
    }
}



