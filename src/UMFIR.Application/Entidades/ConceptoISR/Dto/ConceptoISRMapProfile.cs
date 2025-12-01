using AutoMapper;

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
