using Abp.Application.Services.Dto;

namespace UMFIR.Entidades.ConceptoIngreso.Dto
{
    public class PagedConceptoIngresoResultRequestDto : PagedResultRequestDto
    {
        public string Keyword { get; set; }
        public bool? IsActive { get; set; }
    }
}
