using Abp.Application.Services.Dto;

namespace UMFIR.Entidades.ListaValoresNs.Dto
{
    public class PagedListaValoresResultRequestDto : PagedResultRequestDto
    {
        public string Keyword { get; set; }
        public bool? IsActive { get; set; }
    }
}

