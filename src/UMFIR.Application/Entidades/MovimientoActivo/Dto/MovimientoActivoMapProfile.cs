using AutoMapper;
using UMFIR.Entidades.ActivoFijo;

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
