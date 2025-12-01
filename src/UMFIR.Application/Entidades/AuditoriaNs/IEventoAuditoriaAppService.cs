using Abp.Application.Services;
using Abp.Application.Services.Dto;
using System.Collections.Generic;
using System.Threading.Tasks;
using UMFIR.Entidades.AuditoriaNs.Dto;

namespace UMFIR.Entidades.AuditoriaNs
{
    public interface IEventoAuditoriaAppService : IAsyncCrudAppService<EventoAuditoriaDto, long, PagedEventoAuditoriaResultRequestDto, CreateEventoAuditoriaDto, EventoAuditoriaDto>
    {
        Task<PagedResultDto<EventoAuditoriaDto>> GetEventosConFiltros(PagedEventoAuditoriaResultRequestDto input);
        Task<List<EventoAuditoriaDto>> GetEventosCriticos();
        Task<List<EventoAuditoriaDto>> GetEventosPorUsuario(string usuarioId);
        Task MarcarComoInvestigado(long id);
        Task RegistrarEvento(CreateEventoAuditoriaDto input);
    }
}
