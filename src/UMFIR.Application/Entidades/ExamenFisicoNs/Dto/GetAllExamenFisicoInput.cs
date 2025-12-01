using Abp.Application.Services.Dto;

namespace UMFIR.Entidades.ExamenFisicoNs.Dto
{
    public class GetAllExamenFisicoInput : PagedResultRequestDto
    {
        public string Filter { get; set; }
        public string Especialidad { get; set; }
    }


}
