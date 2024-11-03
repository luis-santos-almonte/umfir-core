using Abp.Application.Services.Dto;

namespace UMFIR.Entidades.MotivoConsultaNs.Dto
{
    public class PagedMCResultRequestDto : PagedResultRequestDto
    {
        public string Keyword { get; set; }
        public bool? IsActive { get; set; }
    }
}

