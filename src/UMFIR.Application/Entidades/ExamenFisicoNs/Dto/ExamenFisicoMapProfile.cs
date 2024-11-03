using AutoMapper;

namespace UMFIR.Entidades.ExamenFisicoNs.Dto
{
    public class ExamenFisicoMapProfile : Profile
    {
        public ExamenFisicoMapProfile()
        {
            CreateMap<ExamenFisico, ExamenFisicoDto>();
            CreateMap<ExamenFisicoDto, ExamenFisico>();
        }
    }
}



