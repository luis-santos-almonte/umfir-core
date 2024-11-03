using AutoMapper;

namespace UMFIR.Entidades.ConceptoDeduccion.Dto
{
    public class ConceptoDeduccionMapProfile : Profile
    {
        public ConceptoDeduccionMapProfile()
        {
            CreateMap<ConceptoDeducciones, ConceptoDeduccionDto>();
            CreateMap<ConceptoDeduccionDto, ConceptoDeducciones>();
        }
    }
}
