using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
