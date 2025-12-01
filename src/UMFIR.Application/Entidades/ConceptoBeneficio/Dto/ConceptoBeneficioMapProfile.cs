using AutoMapper;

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
