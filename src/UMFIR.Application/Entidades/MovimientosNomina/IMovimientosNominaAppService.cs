using Abp.Application.Services;
using UMFIR.Entidades.MovimientosNomina.Dto;

namespace UMFIR.Entidades.MovimientosNomina
{
    public interface IMovimientosNominaAppService : IAsyncCrudAppService<MovimientosNominaDto, int, PagedMovimientosNominaResultRequestDto, MovimientosNominaDto, MovimientosNominaDto>
    {
    }
}
