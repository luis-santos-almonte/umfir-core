using Abp.Application.Services;
using Abp.Application.Services.Dto;
using System.Collections.Generic;
using System.Threading.Tasks;
using UMFIR.Entidades.CalidadNs.Dto;

namespace UMFIR.Entidades.CalidadNs
{
    public interface IIndicadorCalidadAppService : IAsyncCrudAppService<IndicadorCalidadDto, int, PagedIndicadorCalidadResultRequestDto, CreateIndicadorCalidadDto, IndicadorCalidadDto>
    {
        Task<PagedResultDto<IndicadorCalidadDto>> GetIndicadoresConFiltros(PagedIndicadorCalidadResultRequestDto input);
        Task<List<IndicadorCalidadDto>> GetIndicadoresActivos();
        Task ActivarIndicador(int id);
        Task DesactivarIndicador(int id);
    }
}
