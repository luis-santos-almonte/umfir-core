using AutoMapper;

namespace UMFIR.Entidades.TemasNs.Dto
{
    public class TemasMapProfile : Profile
    {
        public TemasMapProfile()
        {
            CreateMap<Tema, TemasDto>();
            CreateMap<TemasDto, Tema>();
        }
    }
}
