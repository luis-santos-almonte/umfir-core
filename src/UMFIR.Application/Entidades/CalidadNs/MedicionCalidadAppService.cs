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
    public class MedicionCalidadAppService : AsyncCrudAppService<MedicionCalidad, MedicionCalidadDto, int, PagedMedicionCalidadResultRequestDto, CreateMedicionCalidadDto, MedicionCalidadDto>, IMedicionCalidadAppService
    {
        private readonly IRepository<MedicionCalidad> _repository;
        private readonly IRepository<IndicadorCalidad> _indicadorRepository;

        public MedicionCalidadAppService(
            IRepository<MedicionCalidad> repository,
            IRepository<IndicadorCalidad> indicadorRepository
        ) : base(repository)
        {
            _repository = repository;
            _indicadorRepository = indicadorRepository;
        }

        [HttpGet]
        public async Task<PagedResultDto<MedicionCalidadDto>> GetMedicionesConFiltros(PagedMedicionCalidadResultRequestDto input)
        {
            var query = from medicion in _repository.GetAll()
                        join indicador in _indicadorRepository.GetAll() on medicion.IndicadorCalidadId equals indicador.Id into indicadores
                        from indicador in indicadores.DefaultIfEmpty()
                        where medicion.IsActive
                        select new MedicionCalidadDto
                        {
                            Id = medicion.Id,
                            IndicadorCalidadId = medicion.IndicadorCalidadId,
                            FechaMedicion = medicion.FechaMedicion,
                            PeriodoMedicion = medicion.PeriodoMedicion,
                            ValorNumerador = medicion.ValorNumerador,
                            ValorDenominador = medicion.ValorDenominador,
                            ValorCalculado = medicion.ValorCalculado,
                            UnidadResultado = medicion.UnidadResultado,
                            EstatusResultado = medicion.EstatusResultado,
                            VariacionAnterior = medicion.VariacionAnterior,
                            PorcentajeVariacion = medicion.PorcentajeVariacion,
                            AnalisisTendencia = medicion.AnalisisTendencia,
                            AccionesRequeridas = medicion.AccionesRequeridas,
                            ResponsableAccion = medicion.ResponsableAccion,
                            FechaAccion = medicion.FechaAccion,
                            ObservacionesMedicion = medicion.ObservacionesMedicion,
                            MetodologiaAplicada = medicion.MetodologiaAplicada,
                            FuenteDatosUtilizada = medicion.FuenteDatosUtilizada,
                            DatoValidado = medicion.DatoValidado,
                            ValidadoPor = medicion.ValidadoPor,
                            FechaValidacion = medicion.FechaValidacion,
                            DepartamentoResponsable = medicion.DepartamentoResponsable,
                            FechaCreacion = medicion.FechaCreacion,
                            IsActive = medicion.IsActive,
                            NombreIndicador = indicador != null ? indicador.NombreIndicador : ""
                        };

            // Aplicar filtros
            if (input.IndicadorCalidadId.HasValue)
                query = query.Where(x => x.IndicadorCalidadId == input.IndicadorCalidadId.Value);

            if (!string.IsNullOrWhiteSpace(input.EstatusResultado))
                query = query.Where(x => x.EstatusResultado == input.EstatusResultado);

            if (!string.IsNullOrWhiteSpace(input.PeriodoMedicion))
                query = query.Where(x => x.PeriodoMedicion == input.PeriodoMedicion);

            if (input.FechaDesde.HasValue)
                query = query.Where(x => x.FechaMedicion >= input.FechaDesde.Value);

            if (input.FechaHasta.HasValue)
                query = query.Where(x => x.FechaMedicion <= input.FechaHasta.Value);

            if (input.DatoValidado.HasValue)
                query = query.Where(x => x.DatoValidado == input.DatoValidado.Value);

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(x => x.FechaMedicion)
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount)
                .ToListAsync();

            return new PagedResultDto<MedicionCalidadDto>(totalCount, items);
        }

        [HttpGet]
        public async Task<List<MedicionCalidadDto>> GetMedicionesPorIndicador(int indicadorCalidadId)
        {
            var mediciones = await _repository.GetAll()
                .Where(x => x.IndicadorCalidadId == indicadorCalidadId && x.IsActive)
                .OrderByDescending(x => x.FechaMedicion)
                .ToListAsync();

            return ObjectMapper.Map<List<MedicionCalidadDto>>(mediciones);
        }

        [HttpPost]
        public async Task ValidarMedicion(int id, string validadoPor)
        {
            var medicion = await _repository.GetAsync(id);
            medicion.DatoValidado = true;
            medicion.ValidadoPor = validadoPor;
            medicion.FechaValidacion = DateTime.Now;
            medicion.ModificadoPor = AbpSession.UserId?.ToString();
            medicion.FechaModificacion = DateTime.Now;
            await _repository.UpdateAsync(medicion);
        }

        public override async Task<MedicionCalidadDto> CreateAsync(CreateMedicionCalidadDto input)
        {
            var entity = ObjectMapper.Map<MedicionCalidad>(input);
            entity.FechaCreacion = DateTime.Now;
            entity.CreadoPor = AbpSession.UserId?.ToString();
            entity.IsActive = true;
            entity.TenantId = AbpSession.TenantId ?? 0;
            entity.DatoValidado = false;

            // Calcular valor
            if (entity.ValorDenominador > 0)
            {
                entity.ValorCalculado = (entity.ValorNumerador / entity.ValorDenominador) * 100;
            }

            // Determinar estatus basado en indicador
            var indicador = await _indicadorRepository.GetAsync(entity.IndicadorCalidadId);
            if (indicador != null)
            {
                entity.UnidadResultado = indicador.UnidadMedida;
                entity.EstatusResultado = DeterminarEstatus(entity.ValorCalculado, indicador);
            }

            await _repository.InsertAsync(entity);
            await CurrentUnitOfWork.SaveChangesAsync();

            return ObjectMapper.Map<MedicionCalidadDto>(entity);
        }

        private string DeterminarEstatus(decimal valor, IndicadorCalidad indicador)
        {
            if (indicador.MetaObjetivo.HasValue && valor >= indicador.MetaObjetivo.Value)
                return "Cumple";
            if (indicador.UmbralCritico.HasValue && valor < indicador.UmbralCritico.Value)
                return "No Cumple";
            return "En Riesgo";
        }
    }
}
