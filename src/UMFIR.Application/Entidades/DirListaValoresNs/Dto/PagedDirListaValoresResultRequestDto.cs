using Abp.Application.Services.Dto;

namespace UMFIR.Entidades.DirListaValoresNs.Dto
{
    public class PagedDirListaValoresResultRequestDto : PagedResultRequestDto
    {
        public string Keyword { get; set; }
        public bool? IsActive { get; set; }
    }
}

