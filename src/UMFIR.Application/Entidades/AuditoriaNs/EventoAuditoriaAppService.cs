using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using UMFIR.Authorization;
using UMFIR.Entidades.AuditoriaLogNs;
using UMFIR.Entidades.AuditoriaNs.Dto;

namespace UMFIR.Entidades.AuditoriaNs
{
    [AbpAuthorize(PermissionNames.Pages_Users)]
    public class EventoAuditoriaAppService : AsyncCrudAppService<EventoAuditoria, EventoAuditoriaDto, long, PagedEventoAuditoriaResultRequestDto, CreateEventoAuditoriaDto, EventoAuditoriaDto>, IEventoAuditoriaAppService
    {
        private readonly IRepository<EventoAuditoria, long> _repository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public EventoAuditoriaAppService(
            IRepository<EventoAuditoria, long> repository,
            IHttpContextAccessor httpContextAccessor
        ) : base(repository)
        {
            _repository = repository;
            _httpContextAccessor = httpContextAccessor;
        }

        [HttpGet]
        public async Task<PagedResultDto<EventoAuditoriaDto>> GetEventosConFiltros(PagedEventoAuditoriaResultRequestDto input)
        {
            var query = _repository.GetAll().Where(x => x.IsActive);

            // Aplicar filtros
            if (!string.IsNullOrWhiteSpace(input.TipoEvento))
                query = query.Where(x => x.TipoEvento == input.TipoEvento);

            if (!string.IsNullOrWhiteSpace(input.CategoriaEvento))
                query = query.Where(x => x.CategoriaEvento == input.CategoriaEvento);

            if (!string.IsNullOrWhiteSpace(input.AccionEjecutada))
                query = query.Where(x => x.AccionEjecutada == input.AccionEjecutada);

            if (!string.IsNullOrWhiteSpace(input.UsuarioId))
                query = query.Where(x => x.UsuarioId == input.UsuarioId);

            if (!string.IsNullOrWhiteSpace(input.ModuloSistema))
                query = query.Where(x => x.ModuloSistema == input.ModuloSistema);

            if (!string.IsNullOrWhiteSpace(input.NivelSeveridad))
                query = query.Where(x => x.NivelSeveridad == input.NivelSeveridad);

            if (input.FechaDesde.HasValue)
                query = query.Where(x => x.FechaEvento >= input.FechaDesde.Value);

            if (input.FechaHasta.HasValue)
                query = query.Where(x => x.FechaEvento <= input.FechaHasta.Value);

            if (input.EsEventoCritico.HasValue)
                query = query.Where(x => x.EsEventoCritico == input.EsEventoCritico.Value);

            if (input.RequiereInvestigacion.HasValue)
                query = query.Where(x => x.RequiereInvestigacion == input.RequiereInvestigacion.Value);

            if (!string.IsNullOrWhiteSpace(input.EntidadAfectada))
                query = query.Where(x => x.EntidadAfectada == input.EntidadAfectada);

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(x => x.FechaEvento)
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount)
                .ToListAsync();

            return new PagedResultDto<EventoAuditoriaDto>(totalCount, ObjectMapper.Map<List<EventoAuditoriaDto>>(items));
        }

        [HttpGet]
        public async Task<List<EventoAuditoriaDto>> GetEventosCriticos()
        {
            var eventos = await _repository.GetAll()
                .Where(x => x.EsEventoCritico && x.IsActive)
                .OrderByDescending(x => x.FechaEvento)
                .Take(100)
                .ToListAsync();

            return ObjectMapper.Map<List<EventoAuditoriaDto>>(eventos);
        }

        [HttpGet]
        public async Task<List<EventoAuditoriaDto>> GetEventosPorUsuario(string usuarioId)
        {
            var eventos = await _repository.GetAll()
                .Where(x => x.UsuarioId == usuarioId && x.IsActive)
                .OrderByDescending(x => x.FechaEvento)
                .Take(100)
                .ToListAsync();

            return ObjectMapper.Map<List<EventoAuditoriaDto>>(eventos);
        }

        [HttpPost]
        public async Task MarcarComoInvestigado(long id)
        {
            var evento = await _repository.GetAsync(id);
            evento.RequiereInvestigacion = false;
            await _repository.UpdateAsync(evento);
        }

        [HttpPost]
        public async Task RegistrarEvento(CreateEventoAuditoriaDto input)
        {
            var entity = ObjectMapper.Map<EventoAuditoria>(input);
            entity.FechaEvento = DateTime.Now;
            entity.UsuarioId = AbpSession.UserId?.ToString();
            entity.IsActive = true;
            entity.TenantId = AbpSession.TenantId ?? 0;
            entity.EsInmutable = true;
            entity.AccesoAutorizado = true;

            // Obtener informacion del contexto HTTP
            var httpContext = _httpContextAccessor?.HttpContext;
            if (httpContext != null)
            {
                entity.DireccionIP = httpContext.Connection.RemoteIpAddress?.ToString();
                entity.UserAgent = httpContext.Request.Headers["User-Agent"].ToString();
                entity.SesionId = httpContext.Session?.Id;
            }

            // Generar hash de integridad
            entity.HashIntegridad = GenerarHashIntegridad(entity);

            await _repository.InsertAsync(entity);
            await CurrentUnitOfWork.SaveChangesAsync();
        }

        public override async Task<EventoAuditoriaDto> CreateAsync(CreateEventoAuditoriaDto input)
        {
            var entity = ObjectMapper.Map<EventoAuditoria>(input);
            entity.FechaEvento = DateTime.Now;
            entity.UsuarioId = AbpSession.UserId?.ToString();
            entity.IsActive = true;
            entity.TenantId = AbpSession.TenantId ?? 0;
            entity.EsInmutable = true;
            entity.AccesoAutorizado = true;

            // Obtener informacion del contexto HTTP
            var httpContext = _httpContextAccessor?.HttpContext;
            if (httpContext != null)
            {
                entity.DireccionIP = httpContext.Connection.RemoteIpAddress?.ToString();
                entity.UserAgent = httpContext.Request.Headers["User-Agent"].ToString();
                entity.SesionId = httpContext.Session?.Id;
            }

            // Generar hash de integridad
            entity.HashIntegridad = GenerarHashIntegridad(entity);

            await _repository.InsertAsync(entity);
            await CurrentUnitOfWork.SaveChangesAsync();

            return ObjectMapper.Map<EventoAuditoriaDto>(entity);
        }

        private string GenerarHashIntegridad(EventoAuditoria evento)
        {
            var data = $"{evento.TipoEvento}|{evento.AccionEjecutada}|{evento.UsuarioId}|{evento.FechaEvento:O}|{evento.EntidadAfectada}|{evento.EntidadId}";
            using (var sha256 = SHA256.Create())
            {
                var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(data));
                return Convert.ToBase64String(bytes);
            }
        }

        // Sobrescribir Update y Delete para prevenir modificaciones en eventos de auditoria
        public override Task<EventoAuditoriaDto> UpdateAsync(EventoAuditoriaDto input)
        {
            throw new Abp.UI.UserFriendlyException("Los eventos de auditoria son inmutables y no pueden ser modificados.");
        }

        public override Task DeleteAsync(EntityDto<long> input)
        {
            throw new Abp.UI.UserFriendlyException("Los eventos de auditoria son inmutables y no pueden ser eliminados.");
        }
    }
}
