using AutoMapper;

namespace UMFIR.Entidades.MovimientoMaterial.Dto
{
    public class MovimientoMaterialMapProfile : Profile
    {
        public MovimientoMaterialMapProfile()
        {
            CreateMap<MovimientosMateriales, MovimientoMaterialDto>();
            CreateMap<MovimientoMaterialDto, MovimientosMateriales>();
        }
    }
}
