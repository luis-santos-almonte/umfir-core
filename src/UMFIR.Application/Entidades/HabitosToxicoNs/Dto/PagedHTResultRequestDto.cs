using Abp.Application.Services.Dto;

namespace UMFIR.Entidades.HabitosToxicoNs
{
    public class PagedHTResultRequestDto : PagedResultRequestDto
    {
        public string Keyword { get; set; }
        public bool? IsActive { get; set; }
    }
}

