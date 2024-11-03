using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using UMFIR.Entidades.Empleado.Dto;
using UMFIR.Entidades.Empleado;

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
