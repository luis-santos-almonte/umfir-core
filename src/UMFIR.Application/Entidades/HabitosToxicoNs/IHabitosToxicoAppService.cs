using Abp.Application.Services;
using UMFIR.Entidades.HabitosToxicoNs.Dto;

namespace UMFIR.Entidades.HabitosToxicoNs
{
    public interface IHabitosToxicoAppService : IAsyncCrudAppService<HabitosToxicoDto, int, PagedHTResultRequestDto, HabitosToxicoDto, HabitosToxicoDto>
    {

    }
}
