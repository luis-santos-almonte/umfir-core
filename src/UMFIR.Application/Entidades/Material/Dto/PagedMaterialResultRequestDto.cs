using Abp.Application.Services.Dto;

namespace UMFIR.Entidades.Material.Dto
{
    public class PagedMaterialResultRequestDto : PagedResultRequestDto
    {
        public string Keyword { get; set; }
        public bool? IsActive { get; set; }
    }
}