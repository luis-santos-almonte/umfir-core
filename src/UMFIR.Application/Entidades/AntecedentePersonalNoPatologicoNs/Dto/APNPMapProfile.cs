using AutoMapper;

namespace UMFIR.Entidades.AntecedentePersonalNoPatologicoNs.Dto
{
    public class APNPMapProfile : Profile
    {
        public APNPMapProfile()
        {
            CreateMap<AntecendetePersonalNoPatologico, AntecendetePersonalNoPatologicoDto>();
            CreateMap<AntecendetePersonalNoPatologicoDto, AntecendetePersonalNoPatologico>();
        }
    }
}



