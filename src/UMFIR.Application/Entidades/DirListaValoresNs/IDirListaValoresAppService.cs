using Abp.Application.Services;
using UMFIR.Entidades.DirListaValoresNs.Dto;

namespace UMFIR.Entidades.DirListaValoresNs
{
    public interface IDirListaValoresAppService : IAsyncCrudAppService<Dir_ListaValoresDto, int, PagedDirListaValoresResultRequestDto, Dir_ListaValoresDto, Dir_ListaValoresDto>
    {
    }
}

