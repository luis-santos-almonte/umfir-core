using Abp.Application.Services.Dto;

namespace UMFIR.Entidades.CitaNs.Dto
{
    public class PagedCitaResultRequestDto : PagedResultRequestDto
    {
        public string Keyword { get; set; }
        public bool? IsActive { get; set; }
    }
}

