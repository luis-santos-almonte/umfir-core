using Abp.Application.Services.Dto;

namespace UMFIR.Entidades.ActivoFijo.Dto
{
    public class PagedActivoFijoResultRequestDto : PagedResultRequestDto
    {
        public string Keyword { get; set; }
        public bool? IsActive { get; set; }
    }
}