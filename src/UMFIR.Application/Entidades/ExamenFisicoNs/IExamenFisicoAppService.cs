using Abp.Application.Services;
using UMFIR.Entidades.ExamenFisicoNs.Dto;
using UMFIR.Entidades.HabitosToxicoNs;

namespace UMFIR.Entidades.ExamenFisicoNs
{
    public interface IExamenFisicoAppService : IAsyncCrudAppService<ExamenFisicoDto, int, PagedHTResultRequestDto, ExamenFisicoDto, ExamenFisicoDto>
    {

    }
}
