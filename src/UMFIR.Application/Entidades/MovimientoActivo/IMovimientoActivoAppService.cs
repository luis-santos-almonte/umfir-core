using Abp.Application.Services;
using UMFIR.Entidades.MovimientoActivo.Dto;

namespace UMFIR.Entidades.MovimientoActivo
{
    public interface IMovimientoActivoAppService : IAsyncCrudAppService<MovimientoActivoDto, int, PagedMovimientoActivoResultRequestDto, MovimientoActivoDto, MovimientoActivoDto>
    {
    }
}