using Abp.Application.Services.Dto;

namespace UMFIR.Entidades.ConceptoPrestamo.Dto
{
    public class PagedConceptoPrestamoResultRequestDto : PagedResultRequestDto
    {
        public string Keyword { get; set; }
        public bool? IsActive { get; set; }
    }
}