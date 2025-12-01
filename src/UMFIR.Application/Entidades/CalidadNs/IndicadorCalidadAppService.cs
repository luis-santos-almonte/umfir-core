using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UMFIR.Authorization;
using UMFIR.Entidades.CalidadAseguramientoNs;
using UMFIR.Entidades.CalidadNs.Dto;

namespace UMFIR.Entidades.CalidadNs
{
    [AbpAuthorize(PermissionNames.Pages_Users)]
    public class IndicadorCalidadAppService : AsyncCrudAppService<IndicadorCalidad, IndicadorCalidadDto, int, PagedIndicadorCalidadResultRequestDto, CreateIndicadorCalidadDto, IndicadorCalidadDto>, IIndicadorCalidadAppService
    {
        private readonly IRepository<IndicadorCalidad> _repository;

        public IndicadorCalidadAppService(IRepository<IndicadorCalidad> repository) : base(repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<PagedResultDto<IndicadorCalidadDto>> GetIndicadoresConFiltros(PagedIndicadorCalidadResultRequestDto input)
        {
            var query = _repository.GetAll();

            // Aplicar filtros
            if (!string.IsNullOrWhiteSpace(input.CategoriaIndicador))
                query = query.Where(x => x.CategoriaIndicador == input.CategoriaIndicador);

            if (!string.IsNullOrWhiteSpace(input.AreaAplicacion))
                query = query.Where(x => x.AreaAplicacion == input.AreaAplicacion);

            if (!string.IsNullOrWhiteSpace(input.FrecuenciaMedicion))
                query = query.Where(x => x.FrecuenciaMedicion == input.FrecuenciaMedicion);

            if (input.EstaActivo.HasValue)
                query = query.Where(x => x.EstaActivo == input.EstaActivo.Value);

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(x => x.NombreIndicador)
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount)
                .ToListAsync();

            return new PagedResultDto<IndicadorCalidadDto>(totalCount, ObjectMapper.Map<List<IndicadorCalidadDto>>(items));
        }

        [HttpGet]
        public async Task<List<IndicadorCalidadDto>> GetIndicadoresActivos()
        {
            var indicadores = await _repository.GetAll()
                .Where(x => x.EstaActivo)
                .OrderBy(x => x.NombreIndicador)
                .ToListAsync();

            return ObjectMapper.Map<List<IndicadorCalidadDto>>(indicadores);
        }

        [HttpPost]
        public async Task ActivarIndicador(int id)
        {
            var indicador = await _repository.GetAsync(id);
            indicador.EstaActivo = true;
            indicador.ModificadoPor = AbpSession.UserId?.ToString();
            indicador.FechaModificacion = DateTime.Now;
            await _repository.UpdateAsync(indicador);
        }

        [HttpPost]
        public async Task DesactivarIndicador(int id)
        {
            var indicador = await _repository.GetAsync(id);
            indicador.EstaActivo = false;
            indicador.FechaDiscontinuacion = DateTime.Now;
            indicador.ModificadoPor = AbpSession.UserId?.ToString();
            indicador.FechaModificacion = DateTime.Now;
            await _repository.UpdateAsync(indicador);
        }

        public override async Task<IndicadorCalidadDto> CreateAsync(CreateIndicadorCalidadDto input)
        {
            var entity = ObjectMapper.Map<IndicadorCalidad>(input);
            entity.FechaCreacion = DateTime.Now;
            entity.CreadoPor = AbpSession.UserId?.ToString();
            entity.EstaActivo = true;
            entity.TenantId = AbpSession.TenantId ?? 0;

            await _repository.InsertAsync(entity);
            await CurrentUnitOfWork.SaveChangesAsync();

            return ObjectMapper.Map<IndicadorCalidadDto>(entity);
        }
    }
}
