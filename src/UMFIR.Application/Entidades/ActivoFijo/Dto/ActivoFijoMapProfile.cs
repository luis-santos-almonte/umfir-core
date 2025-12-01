using AutoMapper;

namespace UMFIR.Entidades.ActivoFijo.Dto
{
    public class ActivoFijoMapProfile : Profile
    {
        public ActivoFijoMapProfile()
        {
            CreateMap<ActivosFijos, ActivoFijoDto>();
            CreateMap<ActivoFijoDto, ActivosFijos>();
        }
    }
}
