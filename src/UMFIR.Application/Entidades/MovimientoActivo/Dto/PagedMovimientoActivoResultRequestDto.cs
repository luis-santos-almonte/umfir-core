using Abp.Application.Services.Dto;

namespace UMFIR.Entidades.MovimientoActivo.Dto
{
    public class PagedMovimientoActivoResultRequestDto : PagedResultRequestDto
    {
        public string Keyword { get; set; }
        public bool? IsActive { get; set; }
    }
}