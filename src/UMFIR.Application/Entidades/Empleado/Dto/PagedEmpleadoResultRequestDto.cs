using Abp.Application.Services.Dto;

namespace UMFIR.Entidades.Empleado.Dto
{
    public class PagedEmpleadoResultRequestDto : PagedResultRequestDto
    {
        public string Keyword { get; set; }
        public bool? IsActive { get; set; }
    }
}