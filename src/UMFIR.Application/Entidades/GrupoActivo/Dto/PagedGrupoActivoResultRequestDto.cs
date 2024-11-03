using Abp.Application.Services.Dto;

namespace UMFIR.Entidades.GrupoActivo.Dto
{
    public class PagedGrupoActivoResultRequestDto : PagedResultRequestDto
    {
        public string Keyword { get; set; }
        public bool? IsActive { get; set; }
    }
}