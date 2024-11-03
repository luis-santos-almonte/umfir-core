using AutoMapper;

namespace UMFIR.Entidades.HistorialClinicoActualNs.Dto
{
    public class HistorialClinicoActualMapProfile : Profile
    {
        public HistorialClinicoActualMapProfile()
        {
            CreateMap<HistorialClinicoActual, HistorialClinicoActualDto>();
            CreateMap<HistorialClinicoActualDto, HistorialClinicoActual>();
        }
    }
}



