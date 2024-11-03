using Abp.Application.Services;
using UMFIR.Entidades.ConceptoIngreso.Dto;

namespace UMFIR.Entidades.ConceptoIngreso
{
    public interface IConceptoIngresoAppService : IAsyncCrudAppService<ConceptoIngresoDto, int, PagedConceptoIngresoResultRequestDto, ConceptoIngresoDto, ConceptoIngresoDto>
    {
    }
}
