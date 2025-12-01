using AutoMapper;
using UMFIR.Entidades.ElegibilidadBeneficios;

namespace UMFIR.Entidades.ElegibilidadBeneficiosNs.Dto
{
    public class ElegibilidadBeneficiosMapProfile : Profile
    {
        public ElegibilidadBeneficiosMapProfile()
        {
            CreateMap<ElegibilidadBeneficios.ElegibilidadBeneficios, ElegibilidadBeneficiosDto>();
            CreateMap<ElegibilidadBeneficiosDto, ElegibilidadBeneficios.ElegibilidadBeneficios>();
            CreateMap<CreateElegibilidadBeneficiosDto, ElegibilidadBeneficios.ElegibilidadBeneficios>();
        }
    }
}
