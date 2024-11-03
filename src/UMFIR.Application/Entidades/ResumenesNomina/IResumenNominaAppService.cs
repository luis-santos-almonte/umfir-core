using Abp.Application.Services;
using UMFIR.Entidades.ResumenesNomina.Dto;

namespace UMFIR.Entidades.ResumenesNomina
{
    public interface IResumenNominaAppService : IAsyncCrudAppService<ResumenNominaDto, int, PagedResumenNominaResultRequestDto, ResumenNominaDto, ResumenNominaDto>
    {
    }
}