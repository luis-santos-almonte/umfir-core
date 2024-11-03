using Abp.Application.Services;
using UMFIR.Entidades.AntecedentePersonalPatologicoNs.Dto;

namespace UMFIR.Entidades.AntecendentePersonalPatologicoNs
{
    public interface IAntecedenteppAppService : IAsyncCrudAppService<AntecendetePersonalPatologicoDto, int, PagedAPPResultRequestDto, AntecendetePersonalPatologicoDto, AntecendetePersonalPatologicoDto>
    {

    }
}
