using Abp.Application.Services;
using UMFIR.Entidades.ConceptoISR.Dto;

namespace UMFIR.Entidades.ConceptoISR
{
    public interface IConceptoISRAppService : IAsyncCrudAppService<ConceptoISRDto, int, PagedConceptoISRResultRequestDto, ConceptoISRDto, ConceptoISRDto>
    {
    }
}
