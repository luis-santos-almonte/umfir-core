using Abp.Application.Services.Dto;

namespace UMFIR.Entidades.DiagnosticoNs
{
    public class PagedDiagnosticoResultRequestDto : PagedResultRequestDto
    {
        public string Keyword { get; set; }
        public bool? IsActive { get; set; }
    }
}

