using Abp.Application.Services;
using UMFIR.Entidades.HistorialClinicoActualNs.Dto;
namespace UMFIR.Entidades.HistorialClinicoActualNs
{
    public interface IHistorialClinicoActualAppService : IAsyncCrudAppService<HistorialClinicoActualDto, int, PagedHistorialClinicoActualResultRequestDto, HistorialClinicoActualDto, HistorialClinicoActualDto>
    {

    }
}
