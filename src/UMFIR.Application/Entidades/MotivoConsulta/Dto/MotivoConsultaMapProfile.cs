using AutoMapper;

namespace UMFIR.Entidades.MotivoConsultaNs.Dto
{
    public class MotivoConsultaMapProfile : Profile
    {
        public MotivoConsultaMapProfile()
        {
            CreateMap<MotivoConsulta, MotivoConsultaDto>();
            CreateMap<MotivoConsultaDto, MotivoConsulta>();
        }
    }
}



