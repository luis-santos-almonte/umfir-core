using AutoMapper;
using UMFIR.Entidades.MovimientosNomina.Dto;

namespace UMFIR.Entidades.GrupoActivo.Dto
{
    public class GrupoActivoMapProfile : Profile
    {
        public GrupoActivoMapProfile()
        {
            CreateMap<GruposActivos, GrupoActivoDto>();
            CreateMap<GrupoActivoDto, GruposActivos>();
        }
    }
}
