using Abp.Application.Services.Dto;

namespace UMFIR.Entidades.AntecedentePersonalPatologicoNs.Dto
{
    public class PagedAPPResultRequestDto : PagedResultRequestDto
    {
        public string Keyword { get; set; }
        public bool? IsActive { get; set; }
    }
}

