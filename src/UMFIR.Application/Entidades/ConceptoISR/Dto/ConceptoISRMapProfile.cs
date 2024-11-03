using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using UMFIR.Entidades.ConceptoISR.Dto;
using UMFIR.Entidades.ConceptoISR;

namespace UMFIR.Entidades.ConceptoISR.Dto
{
    public class ConceptoISRMapProfile : Profile
    {
        public ConceptoISRMapProfile()
        {
            CreateMap<ConceptoISR, ConceptoISRDto>();
            CreateMap<ConceptoISRDto, ConceptoISR>();
        }
    }
}
