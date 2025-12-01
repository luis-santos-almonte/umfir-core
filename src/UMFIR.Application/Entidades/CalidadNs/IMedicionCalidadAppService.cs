using Abp.Application.Services;
using Abp.Application.Services.Dto;
using System.Collections.Generic;
using System.Threading.Tasks;
using UMFIR.Entidades.CalidadNs.Dto;

namespace UMFIR.Entidades.CalidadNs
{
    public interface IMedicionCalidadAppService : IAsyncCrudAppService<MedicionCalidadDto, int, PagedMedicionCalidadResultRequestDto, CreateMedicionCalidadDto, MedicionCalidadDto>
    {
        Task<PagedResultDto<MedicionCalidadDto>> GetMedicionesConFiltros(PagedMedicionCalidadResultRequestDto input);
        Task<List<MedicionCalidadDto>> GetMedicionesPorIndicador(int indicadorCalidadId);
        Task ValidarMedicion(int id, string validadoPor);
    }
}
