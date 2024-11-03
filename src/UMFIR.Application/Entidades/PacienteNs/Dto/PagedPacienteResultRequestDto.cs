using Abp.Application.Services.Dto;

namespace UMFIR.Entidades.PacienteNs.Dto
{
    public class PagedPacientetResultRequestDto : PagedResultRequestDto
    {
        public string Keyword { get; set; }
        public bool? IsActive { get; set; }
    }
}

