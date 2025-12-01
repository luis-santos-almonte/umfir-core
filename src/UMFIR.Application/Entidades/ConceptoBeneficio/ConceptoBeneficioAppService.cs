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
using UMFIR.Entidades.ConceptoBeneficio.Dto;

namespace UMFIR.Entidades.ConceptoBeneficio
{ 
    [AbpAuthorize(PermissionNames.Pages_Users, PermissionNames.Pages_GrupoFinanzas, PermissionNames.Pages_Beneficios)]

    public class ConceptoBeneficioAppService :
        AsyncCrudAppService<ConceptoBeneficios, ConceptoBeneficioDto, int, PagedConceptoBeneficioResultRequestDto, ConceptoBeneficioDto, ConceptoBeneficioDto>,
        IConceptoBeneficioAppService
    {
        private readonly IRepository<ConceptoBeneficios, int> _conceptoBeneficioRepository;
        private readonly IAbpSession _abpSession;
        private readonly LogInManager _logInManager;

        public ConceptoBeneficioAppService(
            IRepository<ConceptoBeneficios, int> conceptoBeneficiosRepository,
            IAbpSession abpSession,
            LogInManager logInManager) : base(conceptoBeneficiosRepository)
        {
            _conceptoBeneficioRepository = conceptoBeneficiosRepository;
            _abpSession = abpSession;
            _logInManager = logInManager;
        }

        public override async Task<ConceptoBeneficioDto> CreateAsync(ConceptoBeneficioDto input)
        {
            CheckCreatePermission();

            try
            {
                var conceptoBeneficio = ObjectMapper.Map<ConceptoBeneficios>(input);

                conceptoBeneficio.Descripcion = input.Descripcion;
                conceptoBeneficio.Monto = input.Monto;
                conceptoBeneficio.Porcentaje = input.Porcentaje;
                conceptoBeneficio.EsFijo = input.EsFijo;
                conceptoBeneficio.VisibleVoucherEmpleado = input.VisibleVoucherEmpleado;
                conceptoBeneficio.DespuesImpuestos = input.DespuesImpuestos;
                conceptoBeneficio.IsActive = input.IsActive;
                conceptoBeneficio.Inicio = input.Inicio;
                conceptoBeneficio.Fin = input.Fin;

                if (_abpSession.TenantId == null || _abpSession.TenantId.Value.Equals(null))
                {
                    throw new EntityNotFoundException(typeof(ConceptoBeneficios), input.Id);
                }

                conceptoBeneficio.TenantId = _abpSession.TenantId.Value;
                conceptoBeneficio.CreatedAt = DateTime.Now;
                conceptoBeneficio.UpdatedAt = DateTime.Now;

                var result = await _conceptoBeneficioRepository.InsertAsync(conceptoBeneficio);

                await CurrentUnitOfWork.SaveChangesAsync();
                return MapToEntityDto(result);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }

        public override async Task<ConceptoBeneficioDto> UpdateAsync(ConceptoBeneficioDto input)
        {
            CheckUpdatePermission();
            var ConceptoBeneficio = await _conceptoBeneficioRepository.GetAsync(input.Id);
            MapToEntity(input, ConceptoBeneficio);

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(ConceptoBeneficio);
        }

        public override Task<PagedResultDto<ConceptoBeneficioDto>> GetAllAsync(PagedConceptoBeneficioResultRequestDto input)
        {
            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }

            try
            {
                int number;
                var query = _conceptoBeneficioRepository.GetAll()
                    .WhereIf(!input.Keyword.IsNullOrWhiteSpace(), x =>
                        x.Descripcion.ToLower().Contains(input.Keyword.ToLower())
                        || (int.TryParse(input.Keyword, out number) && x.Monto == number)
                        || (int.TryParse(input.Keyword, out number) && x.Porcentaje == number)
                        || (int.TryParse(input.Keyword, out number) && x.Id == number)
                    )
                    .WhereIf(_abpSession.TenantId != null, p => p.TenantId.Equals(_abpSession.TenantId))
                    .OrderByDescending(x => x.Id)
                    .ToList();

                List<ConceptoBeneficios> lista = query
                    .Skip(input.SkipCount)
                    .Take(input.MaxResultCount)
                    .ToList();

                var result =
                    new PagedResultDto<ConceptoBeneficioDto>(query.Count(), ObjectMapper.Map<List<ConceptoBeneficioDto>>(lista));

                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<ConceptoBeneficioDto>(0, new List<ConceptoBeneficioDto>());
                return Task.FromResult(result);
            }
        }

        public Task<PagedResultDto<ConceptoBeneficioDto>> GetAllConceptos(PagedConceptoBeneficioResultRequestDto input, bool onlyFijos)
        {
            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }

            try
            {
                int number;
                var query = _conceptoBeneficioRepository.GetAll()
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

                List<ConceptoBeneficios> lista = query
                    .Skip(input.SkipCount)
                    .Take(input.MaxResultCount)
                    .ToList();

                var result =
                    new PagedResultDto<ConceptoBeneficioDto>(query.Count(), ObjectMapper.Map<List<ConceptoBeneficioDto>>(lista));

                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<ConceptoBeneficioDto>(0, new List<ConceptoBeneficioDto>());
                return Task.FromResult(result);
            }
        }

        protected override void MapToEntity(ConceptoBeneficioDto updateInput, ConceptoBeneficios entity)
        {
            // Manually mapped since TenantDto contains non-editable properties too.
            entity.Descripcion = updateInput.Descripcion;
            entity.Monto = updateInput.Monto;
            entity.Porcentaje = updateInput.Porcentaje;
            entity.EsFijo = updateInput.EsFijo;
            entity.VisibleVoucherEmpleado = updateInput.VisibleVoucherEmpleado;
            entity.DespuesImpuestos = updateInput.DespuesImpuestos;
            entity.IsActive = updateInput.IsActive;
            entity.Inicio = updateInput.Inicio;
            entity.Fin = updateInput.Fin;

            if (_abpSession.TenantId == null || _abpSession.TenantId.Value.Equals(null))
            {
                throw new EntityNotFoundException(typeof(ConceptoBeneficios), updateInput.Id);
            }

            entity.TenantId = _abpSession.TenantId.Value;
            entity.UpdatedAt = DateTime.Now;
        }

        public override async Task DeleteAsync(EntityDto<int> input)
        {
            CheckDeletePermission();
            var conceptoBeneficio = await _conceptoBeneficioRepository.GetAsync(input.Id);
            await _conceptoBeneficioRepository.DeleteAsync(conceptoBeneficio);
        }

        private void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }
    }
}
