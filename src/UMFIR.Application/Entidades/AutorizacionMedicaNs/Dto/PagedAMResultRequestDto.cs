using Abp.Application.Services.Dto;

namespace UMFIR.Entidades.AutorizacionMedicaNs.Dto
{
    public class PagedAMResultRequestDto : PagedResultRequestDto
    {
        public string Keyword { get; set; }
        public bool? IsActive { get; set; }
    }
}

