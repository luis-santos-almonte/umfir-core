using Abp.Application.Services.Dto;

namespace UMFIR.Entidades.ConceptoDeduccion.Dto
{
    public class PagedConceptoDeduccionResultRequestDto : PagedResultRequestDto
    {
        public string Keyword { get; set; }
        public bool? IsActive { get; set; }
    }
}
