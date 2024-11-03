using Abp.Application.Services.Dto;

namespace UMFIR.Entidades.TemasNs.Dto
{
    public class PagedTemasResultRequestDto : PagedResultRequestDto
    {
        public string Keyword { get; set; }
        public bool? IsActive { get; set; }
    }
}

