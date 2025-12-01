using Abp.Application.Services;
using Abp.Application.Services.Dto;
using System.Threading.Tasks;
using UMFIR.Entidades.ResumenesNomina.Dto;

namespace UMFIR.Entidades.ResumenesNomina
{
    public interface IResumenNominaAppService : IAsyncCrudAppService<ResumenNominaDto, int, PagedResumenNominaResultRequestDto, ResumenNominaDto, ResumenNominaDto>
    {
        Task<PagedResultDto<ResumenNominaDto>> GetResumenesPorFecha(string keyword, bool onlyActive, int skipCount, int maxResultCount);
    }
}