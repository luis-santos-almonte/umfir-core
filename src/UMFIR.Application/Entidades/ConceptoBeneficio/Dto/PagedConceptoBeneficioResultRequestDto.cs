using Abp.Application.Services.Dto;

namespace UMFIR.Entidades.ConceptoBeneficio.Dto
{
    public class PagedConceptoBeneficioResultRequestDto : PagedResultRequestDto
    {
        public string Keyword { get; set; }
        public bool? IsActive { get; set; }
    }
}
