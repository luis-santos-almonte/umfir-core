using AutoMapper;

namespace UMFIR.Entidades.MovimientoActivo.Dto
{
    public class MovimientoActivoMapProfile : Profile
    {
        public MovimientoActivoMapProfile()
        {
            CreateMap<MovimientosActivos, MovimientoActivoDto>();
            CreateMap<MovimientoActivoDto, MovimientosActivos>();
        }
    }
}
