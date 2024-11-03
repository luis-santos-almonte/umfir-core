using Abp.Application.Services;
using UMFIR.Entidades.TemasNs.Dto;

namespace UMFIR.Entidades.TemasNs
{
    public interface ITemasAppService : IAsyncCrudAppService<TemasDto, int, PagedTemasResultRequestDto, TemasDto, TemasDto>
    {

    }
}
