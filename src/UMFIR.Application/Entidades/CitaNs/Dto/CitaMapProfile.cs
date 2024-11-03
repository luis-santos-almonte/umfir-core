using AutoMapper;

namespace UMFIR.Entidades.CitaNs.Dto
{
    public class CitaMapProfile : Profile
    {
        public CitaMapProfile()
        {
            CreateMap<Cita, CitaDto>();
            CreateMap<CitaDto, Cita>();
        }
    }
}
