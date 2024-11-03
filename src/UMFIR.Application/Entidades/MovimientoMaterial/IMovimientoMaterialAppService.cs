using Abp.Application.Services;
using UMFIR.Entidades.MovimientoMaterial.Dto;

namespace UMFIR.Entidades.MovimientoMaterial
{
    public interface IMovimientoMaterialAppService : IAsyncCrudAppService<MovimientoMaterialDto, int, PagedMovimientoMaterialResultRequestDto, MovimientoMaterialDto, MovimientoMaterialDto>
    {
    }
}