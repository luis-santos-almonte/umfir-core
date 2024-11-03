using Abp.Application.Services;
using UMFIR.Entidades.Empleado.Dto;

namespace UMFIR.Entidades.Empleado
{
    public interface IEmpleadoAppService : IAsyncCrudAppService<EmpleadoDto, int, PagedEmpleadoResultRequestDto, EmpleadoDto, EmpleadoDto>
    {
    }
}