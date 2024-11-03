using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using UMFIR.Entidades.ConceptoBeneficio.Dto;
using UMFIR.Entidades.ConceptoBeneficio;

namespace UMFIR.Entidades.ConceptoBeneficio.Dto
{
    public class ConceptoBeneficioMapProfile : Profile
    {
        public ConceptoBeneficioMapProfile()
        {
            CreateMap<ConceptoBeneficios, ConceptoBeneficioDto>();
            CreateMap<ConceptoBeneficioDto, ConceptoBeneficios>();
        }
    }
}
