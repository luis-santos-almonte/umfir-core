using Abp.Application.Services.Dto;

namespace UMFIR.Entidades.HistorialClinicoActualNs.Dto
{
    public class PagedHistorialClinicoActualResultRequestDto : PagedResultRequestDto
    {
        public string Keyword { get; set; }
        public bool? IsActive { get; set; }
    }
}

