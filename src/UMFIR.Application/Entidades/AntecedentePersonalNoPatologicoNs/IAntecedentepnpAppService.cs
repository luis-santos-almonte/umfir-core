using Abp.Application.Services;
using UMFIR.Entidades.AntecedentePersonalNoPatologicoNs.Dto;

namespace UMFIR.Entidades.AntecendentePersonalNoPatologicoNs
{
    public interface IAntecedentepnpAppService : IAsyncCrudAppService<AntecendetePersonalNoPatologicoDto, int, PagedAPNPResultRequestDto, AntecendetePersonalNoPatologicoDto, AntecendetePersonalNoPatologicoDto>
    {

    }
}
