using Abp.Application.Services.Dto;

namespace UMFIR.Entidades.ComprobanteDetalle.Dto
{
    public class PagedComprobanteDetalleResultRequestDto : PagedResultRequestDto
    {
        public string Keyword { get; set; }
        public bool? IsActive { get; set; }
    }
}