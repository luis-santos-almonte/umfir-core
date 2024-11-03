using AutoMapper;

namespace UMFIR.Entidades.AutorizacionMedicaNs.Dto
{
    public class AutorizacionMedicaMapProfile : Profile
    {
        public AutorizacionMedicaMapProfile()
        {
            CreateMap<AutorizacionMedica, AutorizacionMedicaDto>()  ;
            CreateMap<AutorizacionMedicaDto, AutorizacionMedica>();
        }
    }
}



