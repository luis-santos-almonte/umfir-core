using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using UMFIR.Entidades.ConceptoIngreso.Dto;
using UMFIR.Entidades.ConceptoIngreso;

namespace UMFIR.Entidades.ConceptoIngreso.Dto
{
    public class ConceptoIngresoMapProfile : Profile
    {
        public ConceptoIngresoMapProfile()
        {
            CreateMap<ConceptoIngresos, ConceptoIngresoDto>();
            CreateMap<ConceptoIngresoDto, ConceptoIngresos>();
        }
    }
}
