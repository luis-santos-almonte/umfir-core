using AutoMapper;

namespace UMFIR.Entidades.Empleado.Dto
{
    public class EmpleadosMapProfile : Profile
    {
        public EmpleadosMapProfile()
        {
            CreateMap<Empleados, EmpleadoDto>();
            CreateMap<EmpleadoDto, Empleados>();
        }
    }
}
