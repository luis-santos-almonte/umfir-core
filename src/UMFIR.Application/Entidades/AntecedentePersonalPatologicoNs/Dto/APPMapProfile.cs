using AutoMapper;

namespace UMFIR.Entidades.AntecedentePersonalPatologicoNs.Dto
{
    public class APPMapProfile : Profile
    {
        public APPMapProfile()
        {
            CreateMap<AntecendetePersonalPatologico, AntecendetePersonalPatologicoDto>();
            CreateMap<AntecendetePersonalPatologicoDto, AntecendetePersonalPatologico>();
        }
    }
}



