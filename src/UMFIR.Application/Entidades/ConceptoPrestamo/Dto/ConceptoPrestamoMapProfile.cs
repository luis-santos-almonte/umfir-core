using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using UMFIR.Entidades.ConceptoPrestamo.Dto;
using UMFIR.Entidades.ConceptoPrestamo;

namespace UMFIR.Entidades.ConceptoPrestamo.Dto
{
    public class ConceptoPrestamoMapProfile : Profile
    {
        public ConceptoPrestamoMapProfile()
        {
            CreateMap<ConceptoPrestamos, ConceptoPrestamoDto>();
            CreateMap<ConceptoPrestamoDto, ConceptoPrestamos>();
        }
    }
}
