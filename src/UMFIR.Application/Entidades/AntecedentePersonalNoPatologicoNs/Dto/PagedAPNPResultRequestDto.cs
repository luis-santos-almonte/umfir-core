using Abp.Application.Services.Dto;

namespace UMFIR.Entidades.AntecedentePersonalNoPatologicoNs.Dto
{
    public class PagedAPNPResultRequestDto : PagedResultRequestDto
    {
        public string Keyword { get; set; }
        public bool? IsActive { get; set; }
    }
}

