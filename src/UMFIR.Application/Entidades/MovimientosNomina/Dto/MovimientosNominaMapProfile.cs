using AutoMapper;

namespace UMFIR.Entidades.MovimientosNomina.Dto
{
    public class MovimientosNominaMapProfile : Profile
    {
        public MovimientosNominaMapProfile()
        {
            CreateMap<MovimientosNomina, MovimientosNominaDto>();
            CreateMap<MovimientosNominaDto, MovimientosNomina>();
        }
    }
}
