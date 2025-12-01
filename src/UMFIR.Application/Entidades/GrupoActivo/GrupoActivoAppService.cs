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
using UMFIR.Entidades.GrupoActivo.Dto;

namespace UMFIR.Entidades.GrupoActivo
{ 
    [AbpAuthorize(PermissionNames.Pages_Users, PermissionNames.Pages_GruposActivos, PermissionNames.Pages_GrupoFinanzas)]
    public class GrupoActivoAppService : AsyncCrudAppService<GruposActivos, GrupoActivoDto, int, PagedGrupoActivoResultRequestDto, GrupoActivoDto, GrupoActivoDto>, IGrupoActivoAppService
    {
        private readonly IRepository<GruposActivos, int> _grupoActivoRepository;
        private readonly IAbpSession _abpSession;
        private readonly LogInManager _logInManager;

        public GrupoActivoAppService(
            IRepository<GruposActivos, int> gruposActivosRepository,
            IAbpSession abpSession,
            LogInManager logInManager) : base(gruposActivosRepository)
        {
            _grupoActivoRepository = gruposActivosRepository;
            _abpSession = abpSession;
            _logInManager = logInManager;
        }

        public override async Task<GrupoActivoDto> CreateAsync(GrupoActivoDto input)
        {
            CheckCreatePermission();
            var grupoActivo = ObjectMapper.Map<GruposActivos>(input);

            grupoActivo.Nombre = input.Nombre;
            grupoActivo.PorcentajeDepreciacion = input.PorcentajeDepreciacion;
            grupoActivo.IsActive = input.IsActive;

            if (_abpSession.TenantId == null || _abpSession.TenantId.Value.Equals(null))
            {
                throw new EntityNotFoundException(typeof(GruposActivos), input.Id);
            }

            grupoActivo.TenantId = _abpSession.TenantId.Value;
            grupoActivo.CreatedAt = DateTime.Now;
            grupoActivo.UpdatedAt = DateTime.Now;

            var result = await _grupoActivoRepository.InsertAsync(grupoActivo);

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(result);
        }

        public override async Task<GrupoActivoDto> UpdateAsync(GrupoActivoDto input)
        {
            CheckUpdatePermission();
            var GrupoActivo = await _grupoActivoRepository.GetAsync(input.Id);
            MapToEntity(input, GrupoActivo);

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(GrupoActivo);
        }

        public override Task<PagedResultDto<GrupoActivoDto>> GetAllAsync(PagedGrupoActivoResultRequestDto input)
        {
            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }

            try
            {
                int id;
                var query = _grupoActivoRepository.GetAll()
                    .WhereIf(!input.Keyword.IsNullOrWhiteSpace(), x =>
                        x.Nombre.ToLower().Contains(input.Keyword.ToLower())
                        || (int.TryParse(input.Keyword, out id) && x.PorcentajeDepreciacion == id)
                        || (int.TryParse(input.Keyword, out id) && x.Id == id)
                    )
                    .WhereIf(_abpSession.TenantId != null, p => p.TenantId.Equals(_abpSession.TenantId))
                    .OrderByDescending(x => x.Id)
                    .ToList();

                List<GruposActivos> lista = query
                    .Skip(input.SkipCount)
                    .Take(input.MaxResultCount)
                    .ToList();

                var result =
                    new PagedResultDto<GrupoActivoDto>(query.Count(), ObjectMapper.Map<List<GrupoActivoDto>>(lista));

                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<GrupoActivoDto>(0, new List<GrupoActivoDto>());
                return Task.FromResult(result);
            }
        }

        protected override void MapToEntity(GrupoActivoDto updateInput, GruposActivos entity)
        {
            // Manually mapped since TenantDto contains non-editable properties too.
            entity.Nombre = updateInput.Nombre;
            entity.PorcentajeDepreciacion = updateInput.PorcentajeDepreciacion;
            entity.IsActive = updateInput.IsActive;

            if (_abpSession.TenantId == null || _abpSession.TenantId.Value.Equals(null))
            {
                throw new EntityNotFoundException(typeof(GruposActivos), updateInput.Id);
            }

            entity.TenantId = _abpSession.TenantId.Value;
            entity.UpdatedAt = DateTime.Now;
        }

        public override async Task DeleteAsync(EntityDto<int> input)
        {
            CheckDeletePermission();
            var grupoActivo = await _grupoActivoRepository.GetAsync(input.Id);
            await _grupoActivoRepository.DeleteAsync(grupoActivo);
        }

        private void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }
    }
}
