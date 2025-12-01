using AutoMapper;

namespace UMFIR.Entidades.DiagnosticoNs.Dto
{

    public class CuentasPorCobrarProfile : Profile
    {
        public CuentasPorCobrarProfile()
        {
            CreateMap<Diagnostico, DiagnosticoDto>();
            CreateMap<DiagnosticoDto, Diagnostico>();
        }
    }
}




