using Abp.Application.Services;
using Abp.Application.Services.Dto;
using System;
using System.Threading.Tasks;
using UMFIR.Entidades.ListaValoresNs.Dto;

namespace UMFIR.Entidades.ListaValoresNs
{
    public interface IListaValoresAppService : IAsyncCrudAppService<ListaValoresDto, int, PagedListaValoresResultRequestDto, ListaValoresDto, ListaValoresDto>
    {
        public Task<Int32> GetTipoMotoAsync(string tipoLista, string codigo);
        public Task<string> ScanDocument(string file);
        public Task<PagedResultDto<ListaDto>> GetTipoListaBloquesAsync(Cie10SearchDto searchDto);
    }
}

