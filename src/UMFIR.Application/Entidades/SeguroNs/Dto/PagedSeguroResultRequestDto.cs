using Abp.Application.Services.Dto;

namespace UMFIR.Entidades.SeguroNs.Dto
{
    public class PagedSeguroResultRequestDto : PagedResultRequestDto
    {
        public string Keyword { get; set; }
        public bool? IsActive { get; set; }
    }
}

