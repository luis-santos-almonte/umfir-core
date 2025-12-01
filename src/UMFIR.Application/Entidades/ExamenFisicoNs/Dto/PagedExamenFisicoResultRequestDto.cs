using Abp.Application.Services.Dto;

namespace UMFIR.Entidades.ExamenFisicoNs.Dto
{
    public class PagedExamenFisicoResultRequestDto : PagedResultRequestDto
    {
        public string Filter { get; set; }
        public string Especialidad { get; set; }
        public int idPaciente { get; set; }
    }
}

