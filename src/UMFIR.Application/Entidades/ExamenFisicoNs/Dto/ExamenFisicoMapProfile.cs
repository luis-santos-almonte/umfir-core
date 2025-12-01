using AutoMapper;

namespace UMFIR.Entidades.ExamenFisicoNs.Dto
{
    public class ExamenFisicoMapProfile : Profile
    {
        public ExamenFisicoMapProfile()
        {

            CreateMap<ExamenFisico, ExamenFisicoDto>();
            CreateMap<CrearEditarExamenFisicoDto, ExamenFisico>();

            // Mapeos automáticos para RespuestaExamenFisico
            CreateMap<RespuestaExamenFisico, RespuestaExamenFisicoDto>();
            CreateMap<GuardarRespuestaExamenFisicoInput, RespuestaExamenFisico>();
        }
    }
}



