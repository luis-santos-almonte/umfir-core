using Abp.Application.Services;
using UMFIR.Entidades.ConceptoDeduccion.Dto;

namespace UMFIR.Entidades.ConceptoDeduccion
{
    public interface IConceptoDeduccionAppService : IAsyncCrudAppService<ConceptoDeduccionDto, int, PagedConceptoDeduccionResultRequestDto, ConceptoDeduccionDto, ConceptoDeduccionDto>
    {
    }
}
