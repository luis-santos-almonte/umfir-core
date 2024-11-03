using Abp.Application.Services;
using UMFIR.Entidades.ListaValoresNs.Dto;

namespace UMFIR.Entidades.ListaValoresNs
{
    public interface IListaAppService : IAsyncCrudAppService<ListaDto, int, PagedListaValoresResultRequestDto, ListaDto, ListaDto>
    {
    }
}

