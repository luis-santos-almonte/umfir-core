using Abp.Application.Services;
using UMFIR.Entidades.GrupoActivo.Dto;

namespace UMFIR.Entidades.GrupoActivo
{
    public interface IGrupoActivoAppService : IAsyncCrudAppService<GrupoActivoDto, int, PagedGrupoActivoResultRequestDto, GrupoActivoDto, GrupoActivoDto>
    {
    }
}