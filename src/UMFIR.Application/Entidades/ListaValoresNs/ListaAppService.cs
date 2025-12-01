using Abp.Application.Services;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.IdentityFramework;
using Abp.Runtime.Session;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UMFIR.Authorization;
using UMFIR.Entidades.ListaValoresNs.Dto;

namespace UMFIR.Entidades.ListaValoresNs
{

    [AbpAuthorize(PermissionNames.Pages_ListaValores)]
    public class ListaAppService : AsyncCrudAppService<ListaValores, ListaDto, int, PagedListaValoresResultRequestDto, ListaDto, ListaDto>, IListaAppService
    {

        private readonly IRepository<ListaValores> _listaRepository;
        private readonly IAbpSession _abpSession;
        private readonly IListaValoresManager _listaManager;
        private readonly LogInManager _logInManager;
        public ListaAppService(
            IRepository<ListaValores> listRepository,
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
        public async Task<List<ListaDto>> GetAllListasAsync()
        {

            var query = await _listaManager.ObtenerListaValores("");
            var result = query.Select(x => new ListaDto { codigo = x.codigo, Descripcion = x.Descripcion, Id = x.Id }).ToList();

            return result;
        }
        /// <inheritdoc/>
        public async Task<List<ListaDto>> GetTipoListasAsync(string tipoLista)
        {

            var query = await _listaManager.ObtenerListaValores(tipoLista);
            var result = query.Select(x => new ListaDto { codigo = x.codigo, Descripcion = x.Descripcion, Id = x.Id }).ToList();

            return result;
        }
        public async Task<List<ListaValoresDto>> GetTipoDescripcionAsync(string tipoLista, string descripcion)
        {
            var query = await _listaManager.FlitrarListaValores(tipoLista, descripcion);
            var result = new List<ListaValoresDto>(ObjectMapper.Map<List<ListaValoresDto>>(query));
            return result;
        }
        public async Task<Int32> GetCountTipoListasAsync(string tipoLista)
        {

            var query = await _listaManager.ObtenerListaValores(tipoLista);
            var totalRecords = query.Count();
            return totalRecords;
        }


        public async Task<List<ListaDto>> GetFiltrarAsync(string tipoLista, string descripcion, int paginaActual, int elementosPorPagina)
        {

           var query = await _listaManager.FlitrarListaValores(tipoLista, descripcion);

            // Calcular el índice de inicio y la cantidad de elemengetFiltrartos a tomar para la paginación
            int indiceInicio = (paginaActual - 1) * elementosPorPagina;
            // var result = query.Select(x => new ListaDto { codigo = x.codigo, Descripcion = x.Descripcion, Id = x.Id }).ToList();
            var result = query
                               .Skip(indiceInicio)
                              .Take(elementosPorPagina)
                              .Select(x => new ListaDto { codigo = x.codigo, Descripcion = x.Descripcion })
                              .ToList();

            return result;
        }
        public async Task<List<ListaDto>> getTipoListaAsync(string tipoLista, int paginaActual, int elementosPorPagina)
        {

            var query = await _listaManager.ObtenerListaValores(tipoLista);
            // Calcular el índice de inicio y la cantidad de elementos a tomar para la paginación
            int indiceInicio = (paginaActual - 1) * elementosPorPagina;
            // var result = query.Select(x => new ListaDto { codigo = x.codigo, Descripcion = x.Descripcion, Id = x.Id }).ToList();
            var result = query.Skip(indiceInicio)
                              .Take(elementosPorPagina)
                              .Select(x => new ListaDto { codigo = x.codigo, Descripcion = x.Descripcion, Id = x.Id })
                              .ToList();

            return result;
        }



        /// <inheritdoc/>
        public async Task<List<ListaDto>> GetTipoCodigoListasAsync(string tipoLista, string codigo)
        {
            var query = await _listaManager.ObtenerListaValores(tipoLista, codigo);
            var result = query.Select(x => new ListaDto { codigo = x.codigo, Descripcion = x.Descripcion, Id = x.Id }).ToList();

            return result;
        }
        public async Task<List<ListaDto>> GetTipoValorListasAsync(string tipoLista, string codigo)
        {
            var query = await _listaManager.ObtenerListaValores(tipoLista, codigo);
            var result = query.Select(x => new ListaDto { codigo = x.codigo, Descripcion = x.Descripcion, Id = x.Id }).ToList();

            return result;
        }
        public async Task<Int32> GetTipoMotoAsync(string tipoLista, string codigo)
        {

            var result = await _listaManager.ObtenerListaValor(tipoLista, codigo);
            return result;
        }
        private void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }


    }
}

