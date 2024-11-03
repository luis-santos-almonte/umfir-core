using Abp.Application.Services.Dto;

namespace UMFIR.Entidades.Comprobante.Dto
{
    public class PagedComprobanteResultRequestDto : PagedResultRequestDto
    {
        public string Keyword { get; set; }
        public bool? IsActive { get; set; }
    }
}