using Abp.Application.Services.Dto;

namespace UMFIR.Entidades.ConceptoISR.Dto
{
    public class PagedConceptoISRResultRequestDto : PagedResultRequestDto
    {
        public string Keyword { get; set; }
        public bool? IsActive { get; set; }
    }
}
