using AutoMapper;
using UMFIR.Entidades.ResumenesNomina;

namespace UMFIR.Entidades.ResumenesNomina.Dto
{
    public class ResumenNominaMapProfile : Profile
    {
        public ResumenNominaMapProfile()
        {
            CreateMap<ResumenesNomina, ResumenNominaDto>();
            CreateMap<ResumenNominaDto, ResumenesNomina>();
        }
    }
}
