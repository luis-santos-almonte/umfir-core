using Abp.Application.Services.Dto;

namespace UMFIR.Entidades.ResumenesNomina.Dto
{
    public class PagedResumenNominaResultRequestDto : PagedResultRequestDto
    {
        public string Keyword { get; set; }
        public bool? IsActive { get; set; }
    }
}