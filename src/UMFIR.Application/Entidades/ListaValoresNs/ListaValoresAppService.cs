using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.IdentityFramework;
using Abp.Runtime.Session;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UMFIR.Authorization;
using UMFIR.Entidades.DiagnosticoNs;
using UMFIR.Entidades.ListaValoresNs.Dto;

namespace UMFIR.Entidades.ListaValoresNs
{
    [AbpAuthorize(PermissionNames.Pages_ListaValores)]
    public class ListaValoresAppService : AsyncCrudAppService<ListaValores, ListaValoresDto, int, PagedListaValoresResultRequestDto, ListaValoresDto, ListaValoresDto>, IListaValoresAppService
    {
        
        
        private readonly IRepository<ListaValores> _listaRepository;
        private readonly IAbpSession _abpSession;
        private readonly IListaValoresManager _listaManager;
        private readonly LogInManager _logInManager;
        public ListaValoresAppService(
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
        public async Task<List<ListaValoresDto>> GetAllListasAsync()
        {

            var query = _listaManager.ObtenerListaValores("");
            var result = new List<ListaValoresDto>(ObjectMapper.Map<List<ListaValoresDto>>(query));
            return result;
        }
        /// <inheritdoc/>
        public async Task<List<ListaDto>> GetTipoListasAsync(string tipoLista)
        {

            var query = await _listaManager.ObtenerListaValores(tipoLista);
            var result = new List<ListaDto>(ObjectMapper.Map<List<ListaDto>>(query));
            return result;
        }

        public async Task<PagedResultDto<ListaDto>> GetTipoListaBloquesAsync(Cie10SearchDto searchDto)
        {
            // Obtener el IQueryable para realizar consultas dinámicas
           // if (!string.IsNullOrWhiteSpace(searchDto.Query))
           

                var query = await _listaManager.FlitrarLista(searchDto.TipoLista, searchDto.Query.Trim().ToLower());
            
            // Filtrar según el término de búsqueda si está presente
            
            // Obtener el total de elementos para la paginación
            var totalCount =   query.Count();

            // Aplicar ordenación, paginación y obtener los elementos
            var items =   query
                .OrderBy(c => c.codigo) // Ordenar por código; ajusta según tus necesidades
                .Skip((searchDto.PageNumber - 1) * searchDto.PageSize)
                .Take(searchDto.PageSize)
                .ToList();

            // Mapear entidades a DTOs
            var dtoItems = ObjectMapper.Map<List<ListaValoresDto>>(items);
              // Devolver el resultado paginado
            return new PagedResultDto<ListaDto>(
                totalCount,
                (IReadOnlyList<ListaDto>)dtoItems
            );
        }
        public async Task<Int32> GetTipoMotoAsync(string tipoLista, string codigo)
        {

            var result = await _listaManager.ObtenerListaValor(tipoLista, codigo);
            return result;
        }
        /// <inheritdoc/>
        public async Task<List<ListaValoresDto>> GetTipoCodigoListasAsync(string tipoLista, string codigo)
        {
            var query = await _listaManager.ObtenerListaValores(tipoLista, codigo);
            var result = new List<ListaValoresDto>(ObjectMapper.Map<List<ListaValoresDto>>(query));
            return result;
        }
        public async Task<List<ListaValoresDto>> GetTipoDescripcionAsync(string tipoLista, string descripcion)
        {
            var query = await _listaManager.FlitrarListaValores(tipoLista, descripcion);
            var result = new List<ListaValoresDto>(ObjectMapper.Map<List<ListaValoresDto>>(query));
            return result;
        }
        private void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }


        public async Task<string> ScanDocument(string file)
        {
            if (file == null || file.Length == 0)
            {
                return "No se proporcionó ningún archivo";
            }
            var base64Document = file;
            /*using (var ms = new MemoryStream())
            {
                file.CopyTo(ms);
                var fileBytes = ms.ToArray();
                var base64Document = Convert.ToBase64String(fileBytes);

                return Ok(new { Base64Document = base64Document });
            }*/
            return base64Document;
        }

        private IActionResult BadRequestResult(string v)
        {
            throw new NotImplementedException();
        }

        private IActionResult Ok(object value)
        {
            return (IActionResult)value;
        }

    }
}

