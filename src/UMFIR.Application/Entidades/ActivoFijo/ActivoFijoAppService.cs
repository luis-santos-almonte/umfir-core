using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Collections.Extensions;
using Abp.Domain.Entities;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.IdentityFramework;
using Abp.Runtime.Session;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UMFIR.Authorization;
using UMFIR.Entidades.ActivoFijo.Dto;
using UMFIR.Entidades.ContabilidadNs;
using UMFIR.Entidades.GrupoActivo;

namespace UMFIR.Entidades.ActivoFijo
{ 
    [AbpAuthorize(PermissionNames.Pages_Users, PermissionNames.Pages_ActivosFijos, PermissionNames.Pages_GrupoFinanzas)]
    
    public class ActivoFijoAppService : AsyncCrudAppService<ActivosFijos, ActivoFijoDto, int, PagedActivoFijoResultRequestDto, ActivoFijoDto, ActivoFijoDto>, IActivoFijoAppService
    {
        private readonly IRepository<ActivosFijos, int> _activoFijoRepository;
        private readonly IRepository<GruposActivos, int> _grupoActivoRepository;
        private readonly IAbpSession _abpSession;
        private readonly LogInManager _logInManager;
        private readonly IContabilidadIntegracionService _contabilidadService;

        public ActivoFijoAppService(
            IRepository<ActivosFijos, int> activosFijosRepository,
            IRepository<GruposActivos, int> grupoActivoRepository,
            IAbpSession abpSession,
            IContabilidadIntegracionService contabilidadService,
            LogInManager logInManager) : base(activosFijosRepository)
        {
            _activoFijoRepository = activosFijosRepository;
            _grupoActivoRepository = grupoActivoRepository;
            _abpSession = abpSession;
            _logInManager = logInManager;
            _contabilidadService = contabilidadService;
        }

        public override async Task<ActivoFijoDto> CreateAsync(ActivoFijoDto input)
        {
            CheckCreatePermission();
            var activoFijo = ObjectMapper.Map<ActivosFijos>(input);

            activoFijo.Descripcion = input.Descripcion;
            activoFijo.IDGrupo = input.IDGrupo;
            activoFijo.Precio = input.Precio;
            activoFijo.Cantidad = input.Cantidad;
            activoFijo.Total = Math.Round(input.Precio * input.Cantidad);
            activoFijo.FechaIngreso = input.FechaIngreso;
            activoFijo.IsActive = input.IsActive;

            if (_abpSession.TenantId == null || _abpSession.TenantId.Value.Equals(null))
            {
                throw new EntityNotFoundException(typeof(ActivosFijos), input.Id);
            }

            activoFijo.TenantId = _abpSession.TenantId.Value;
            activoFijo.CreatedAt = DateTime.Now;
            activoFijo.UpdatedAt = DateTime.Now;

            var activoId = await _activoFijoRepository.InsertAndGetIdAsync(activoFijo);

            await CurrentUnitOfWork.SaveChangesAsync();

            // Generar asiento contable para el alta del activo fijo
            try
            {
                await _contabilidadService.ContabilizarAltaActivoFijoAsync(
                    activoId,
                    activoFijo.Descripcion,
                    activoFijo.IDGrupo,
                    activoFijo.Total,
                    false);
            }
            catch
            {
                // No se interrumpe el flujo principal
            }

            return MapToEntityDto(activoFijo);
        }

        public override async Task<ActivoFijoDto> UpdateAsync(ActivoFijoDto input)
        {
            CheckUpdatePermission();
            var ActivoFijo = await _activoFijoRepository.GetAsync(input.Id);
            MapToEntity(input, ActivoFijo);

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(ActivoFijo);
        }

        public override Task<PagedResultDto<ActivoFijoDto>> GetAllAsync(PagedActivoFijoResultRequestDto input)
        {
            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }

            try
            {
                int id;
                var query = (from activoFijo in _activoFijoRepository.GetAll()
                             join grupoActivo in _grupoActivoRepository.GetAll() on activoFijo.IDGrupo equals grupoActivo.Id
                             where activoFijo.TenantId == _abpSession.TenantId
                             select new ActivoFijoDto
                             {
                                 Id = activoFijo.Id,
                                 Descripcion = activoFijo.Descripcion,
                                 IDGrupo = activoFijo.IDGrupo,
                                 Precio = activoFijo.Precio,
                                 Cantidad = activoFijo.Cantidad,
                                 Total = activoFijo.Total,
                                 MontoDepreciadoAcumulado = activoFijo.MontoDepreciadoAcumulado,
                                 FechaIngreso = activoFijo.FechaIngreso,
                                 IsActive = activoFijo.IsActive,
                                 GruposActivos = grupoActivo
                             }).WhereIf(!input.Keyword.IsNullOrWhiteSpace(),
                        x => x.Descripcion.Contains(input.Keyword) || x.GruposActivos.Nombre.Contains(input.Keyword))
                    .OrderByDescending(x => x.Id)
                    .ToList();

                List<ActivoFijoDto> lista = query
                    .Skip(input.SkipCount)
                    .Take(input.MaxResultCount)
                    .ToList();

                var result =
                    new PagedResultDto<ActivoFijoDto>(query.Count(), ObjectMapper.Map<List<ActivoFijoDto>>(lista));

                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<ActivoFijoDto>(0, new List<ActivoFijoDto>());
                return Task.FromResult(result);
            }
        }

        protected override void MapToEntity(ActivoFijoDto updateInput, ActivosFijos entity)
        {
            // Manually mapped since TenantDto contains non-editable properties too.
            entity.Descripcion = updateInput.Descripcion;
            entity.IDGrupo = updateInput.IDGrupo;
            entity.Precio = updateInput.Precio;
            entity.Cantidad = updateInput.Cantidad;
            entity.Total = updateInput.Total;
            entity.MontoDepreciadoAcumulado = updateInput.MontoDepreciadoAcumulado;
            entity.Total = Math.Round(updateInput.Precio * updateInput.Cantidad);
            entity.FechaIngreso = updateInput.FechaIngreso;
            entity.IsActive = updateInput.IsActive;

            if (_abpSession.TenantId == null || _abpSession.TenantId.Value.Equals(null))
            {
                throw new EntityNotFoundException(typeof(ActivosFijos), updateInput.Id);
            }

            entity.TenantId = _abpSession.TenantId.Value;
            entity.UpdatedAt = DateTime.Now;
        }

        public override async Task DeleteAsync(EntityDto<int> input)
        {
            CheckDeletePermission();
            var activoFijo = await _activoFijoRepository.GetAsync(input.Id);
            await _activoFijoRepository.DeleteAsync(activoFijo);
        }

        private void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }
    }
}
