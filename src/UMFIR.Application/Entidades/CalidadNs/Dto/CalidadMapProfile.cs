using AutoMapper;
using UMFIR.Entidades.CalidadAseguramientoNs;

namespace UMFIR.Entidades.CalidadNs.Dto
{
    public class CalidadMapProfile : Profile
    {
        public CalidadMapProfile()
        {
            CreateMap<IndicadorCalidad, IndicadorCalidadDto>();
            CreateMap<IndicadorCalidadDto, IndicadorCalidad>();
            CreateMap<CreateIndicadorCalidadDto, IndicadorCalidad>();

            CreateMap<MedicionCalidad, MedicionCalidadDto>();
            CreateMap<MedicionCalidadDto, MedicionCalidad>();
            CreateMap<CreateMedicionCalidadDto, MedicionCalidad>();
        }
    }
}
