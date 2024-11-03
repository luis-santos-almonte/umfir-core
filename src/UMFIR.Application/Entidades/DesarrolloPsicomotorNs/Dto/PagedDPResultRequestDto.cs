using Abp.Application.Services.Dto;

namespace UMFIR.Entidades.DesarrolloPsicomotorNs
{
    public class PagedDPResultRequestDto : PagedResultRequestDto
    {
        public string Keyword { get; set; }
        public bool? IsActive { get; set; }
    }
}

