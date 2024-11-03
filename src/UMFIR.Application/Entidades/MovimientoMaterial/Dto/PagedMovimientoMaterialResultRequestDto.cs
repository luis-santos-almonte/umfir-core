using Abp.Application.Services.Dto;

namespace UMFIR.Entidades.MovimientoMaterial.Dto
{
    public class PagedMovimientoMaterialResultRequestDto : PagedResultRequestDto
    {
        public string Keyword { get; set; }
        public bool? IsActive { get; set; }
    }
}