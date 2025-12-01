using AutoMapper;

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
