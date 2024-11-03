using Abp.Application.Services;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.IdentityFramework;
using Abp.Runtime.Session;
using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;
using System.Threading.Tasks;
using UMFIR.Authorization;
using UMFIR.Entidades.Dir_ListaValoresNs;
using UMFIR.Entidades.DirListaValoresNs;
using UMFIR.Entidades.DirListaValoresNs.Dto;

namespace UMFIR.Entidades.ListaValoresNs
{
    [AbpAuthorize(PermissionNames.Pages_DirListaValores)]
    public class DirListaValoresAppService : AsyncCrudAppService<Dir_ListaValores, Dir_ListaValoresDto, int, PagedDirListaValoresResultRequestDto, Dir_ListaValoresDto, Dir_ListaValoresDto>, IDirListaValoresAppService
    {

        private readonly IRepository<Dir_ListaValores> _listaRepository;
        private readonly IAbpSession _abpSession;
        private readonly IListaValoresManager _listaManager;
        private readonly LogInManager _logInManager;
        public DirListaValoresAppService(
            IRepository<Dir_ListaValores> listRepository,
            IAbpSession abpSession,
            IListaValoresManager listaManager,
           LogInManager logInManager) : base(listRepository)
        {
            _listaRepository = listRepository;
            _abpSession = abpSession;
            _logInManager = logInManager;
            _listaManager = listaManager;
        }

        //        /// <inheritdoc/>
        public async Task<List<Dir_ListaValoresDto>> GetAllListasAsync()
        {

            var query = _listaManager.ObtenerListaValores("");
            var result = new List<Dir_ListaValoresDto>(ObjectMapper.Map<List<Dir_ListaValoresDto>>(query));
            return result;
        }
        /// <inheritdoc/>
        public async Task<List<Dir_ListaValoresDto>> GetTipoListasAsync(string tipoLista)
        {

            var query = await _listaManager.ObtenerListaValores(tipoLista);
            var result = new List<Dir_ListaValoresDto>(ObjectMapper.Map<List<Dir_ListaValoresDto>>(query));
            return result;
        }
        /// <inheritdoc/>
        public async Task<List<Dir_ListaValoresDto>> GetTipoCodigoListasAsync(string tipoLista, string codigo)
        {
            var query = await _listaManager.ObtenerListaValores(tipoLista, codigo);
            var result = new List<Dir_ListaValoresDto>(ObjectMapper.Map<List<Dir_ListaValoresDto>>(query));
            return result;
        }

        private void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }


    }
}

