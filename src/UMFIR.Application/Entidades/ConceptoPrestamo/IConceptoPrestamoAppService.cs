using Abp.Application.Services;
using UMFIR.Entidades.ConceptoPrestamo.Dto;

namespace UMFIR.Entidades.ConceptoPrestamo
{
    public interface IConceptoPrestamoAppService : IAsyncCrudAppService<ConceptoPrestamoDto, int, PagedConceptoPrestamoResultRequestDto, ConceptoPrestamoDto, ConceptoPrestamoDto>
    {
    }
}