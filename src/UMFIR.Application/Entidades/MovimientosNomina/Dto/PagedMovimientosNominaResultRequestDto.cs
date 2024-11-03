using Abp.Application.Services.Dto;

namespace UMFIR.Entidades.MovimientosNomina.Dto
{
    public class PagedMovimientosNominaResultRequestDto : PagedResultRequestDto
    {
        public string Keyword { get; set; }
        public bool? IsActive { get; set; }
    }
}