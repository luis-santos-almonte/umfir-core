using Abp.Application.Services.Dto;

namespace UMFIR.Entidades.AntecedenteFamiliarNs
{
    public class PagedAFResultRequestDto : PagedResultRequestDto
    {
        public string Keyword { get; set; }
        public bool? IsActive { get; set; }
    }
}

