using Abp.Application.Services;
using UMFIR.Entidades.ConceptoBeneficio.Dto;

namespace UMFIR.Entidades.ConceptoBeneficio
{
    public interface IConceptoBeneficioAppService : IAsyncCrudAppService<ConceptoBeneficioDto, int, PagedConceptoBeneficioResultRequestDto, ConceptoBeneficioDto, ConceptoBeneficioDto>
    {
    }
}
