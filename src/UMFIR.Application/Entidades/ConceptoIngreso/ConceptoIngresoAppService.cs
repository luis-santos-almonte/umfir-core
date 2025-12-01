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
using UMFIR.Entidades.ConceptoIngreso.Dto;

namespace UMFIR.Entidades.ConceptoIngreso
{
    [AbpAuthorize(PermissionNames.Pages_Users, PermissionNames.Pages_GrupoFinanzas, PermissionNames.Pages_Ingresos)]
    public class ConceptoIngresoAppService : AsyncCrudAppService<ConceptoIngresos, ConceptoIngresoDto, int, PagedConceptoIngresoResultRequestDto, ConceptoIngresoDto, ConceptoIngresoDto>, IConceptoIngresoAppService
    {
        private readonly IRepository<ConceptoIngresos, int> _conceptoIngresoRepository;
        private readonly IAbpSession _abpSession;
        private readonly LogInManager _logInManager;

        public ConceptoIngresoAppService(
            IRepository<ConceptoIngresos, int> conceptoIngresosRepository,
            IAbpSession abpSession,
            LogInManager logInManager) : base(conceptoIngresosRepository)
        {
            _conceptoIngresoRepository = conceptoIngresosRepository;
            _abpSession = abpSession;
            _logInManager = logInManager;
        }

        public override async Task<ConceptoIngresoDto> CreateAsync(ConceptoIngresoDto input)
        {
            CheckCreatePermission();
            var conceptoIngreso = ObjectMapper.Map<ConceptoIngresos>(input);

            conceptoIngreso.Descripcion = input.Descripcion;
            conceptoIngreso.Monto = input.Monto;
            conceptoIngreso.Porcentaje = input.Porcentaje;
            conceptoIngreso.EsFijo = input.EsFijo;
            conceptoIngreso.VisibleVoucherEmpleado = input.VisibleVoucherEmpleado;
            conceptoIngreso.AplicaTSS = input.AplicaTSS;
            conceptoIngreso.IsActive = input.IsActive;
            conceptoIngreso.Inicio = input.Inicio;
            conceptoIngreso.Fin = input.Fin;

            if (_abpSession.TenantId == null || _abpSession.TenantId.Value.Equals(null))
            {
                throw new EntityNotFoundException(typeof(ConceptoIngresos), input.Id);
            }

            conceptoIngreso.TenantId = _abpSession.TenantId.Value;
            conceptoIngreso.CreatedAt = DateTime.Now;
            conceptoIngreso.UpdatedAt = DateTime.Now;

            var result = await _conceptoIngresoRepository.InsertAsync(conceptoIngreso);

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(result);
        }

        public override async Task<ConceptoIngresoDto> UpdateAsync(ConceptoIngresoDto input)
        {
            CheckUpdatePermission();
            var ConceptoIngreso = await _conceptoIngresoRepository.GetAsync(input.Id);
            MapToEntity(input, ConceptoIngreso);

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(ConceptoIngreso);
        }

        public override Task<PagedResultDto<ConceptoIngresoDto>> GetAllAsync(PagedConceptoIngresoResultRequestDto input)
        {
            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }

            try
            {
                int number;
                var query = _conceptoIngresoRepository.GetAll()
                    .WhereIf(!input.Keyword.IsNullOrWhiteSpace(), x =>
                        x.Descripcion.ToLower().Contains(input.Keyword.ToLower())
                        || (int.TryParse(input.Keyword, out number) && x.Monto == number)
                        || (int.TryParse(input.Keyword, out number) && x.Porcentaje == number)
                        || (int.TryParse(input.Keyword, out number) && x.Id == number)
                    )
                    .WhereIf(_abpSession.TenantId != null, p => p.TenantId.Equals(_abpSession.TenantId))
                    .OrderByDescending(x => x.Id)
                    .ToList();


                List<ConceptoIngresos> lista = query
                    .Skip(input.SkipCount)
                    .Take(input.MaxResultCount)
                    .ToList();

                var result =
                    new PagedResultDto<ConceptoIngresoDto>(query.Count(), ObjectMapper.Map<List<ConceptoIngresoDto>>(lista));

                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<ConceptoIngresoDto>(0, new List<ConceptoIngresoDto>());
                return Task.FromResult(result);
            }
        }

        public Task<PagedResultDto<ConceptoIngresoDto>> GetAllConceptos(PagedConceptoIngresoResultRequestDto input, bool onlyFijos)
        {
            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }

            try
            {
                int number;
                var query = _conceptoIngresoRepository.GetAll()
                    .WhereIf(!input.Keyword.IsNullOrWhiteSpace(), x =>
                        x.Descripcion.ToLower().Contains(input.Keyword.ToLower())
                        || (int.TryParse(input.Keyword, out number) && x.Monto == number)
                        || (int.TryParse(input.Keyword, out number) && x.Porcentaje == number)
                        || (int.TryParse(input.Keyword, out number) && x.Id == number)
                    )
                    .WhereIf(_abpSession.TenantId != null, p => p.TenantId.Equals(_abpSession.TenantId))
                    .WhereIf(onlyFijos, x => x.EsFijo)
                    .WhereIf(!onlyFijos, x => !x.EsFijo)
                    .OrderByDescending(x => x.Id)
                    .ToList();


                List<ConceptoIngresos> lista = query
                    .Skip(input.SkipCount)
                    .Take(input.MaxResultCount)
                    .ToList();

                var result =
                    new PagedResultDto<ConceptoIngresoDto>(query.Count(), ObjectMapper.Map<List<ConceptoIngresoDto>>(lista));

                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<ConceptoIngresoDto>(0, new List<ConceptoIngresoDto>());
                return Task.FromResult(result);
            }
        }

        protected override void MapToEntity(ConceptoIngresoDto updateInput, ConceptoIngresos entity)
        {
            // Manually mapped since TenantDto contains non-editable properties too.
            entity.Descripcion = updateInput.Descripcion;
            entity.Monto = updateInput.Monto;
            entity.Porcentaje = updateInput.Porcentaje;
            entity.EsFijo = updateInput.EsFijo;
            entity.VisibleVoucherEmpleado = updateInput.VisibleVoucherEmpleado;
            entity.AplicaTSS = updateInput.AplicaTSS;
            entity.IsActive = updateInput.IsActive;
            entity.Inicio = updateInput.Inicio;
            entity.Fin = updateInput.Fin;

            if (_abpSession.TenantId == null || _abpSession.TenantId.Value.Equals(null))
            {
                throw new EntityNotFoundException(typeof(ConceptoIngresos), updateInput.Id);
            }

            entity.TenantId = _abpSession.TenantId.Value;
            entity.UpdatedAt = DateTime.Now;
        }

        public override async Task DeleteAsync(EntityDto<int> input)
        {
            CheckDeletePermission();
            var conceptoIngreso = await _conceptoIngresoRepository.GetAsync(input.Id);
            await _conceptoIngresoRepository.DeleteAsync(conceptoIngreso);
        }

        private void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }

    }
}
