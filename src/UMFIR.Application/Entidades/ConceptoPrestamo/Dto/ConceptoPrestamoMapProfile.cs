using AutoMapper;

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
