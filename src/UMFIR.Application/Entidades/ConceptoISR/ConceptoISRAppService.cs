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
using UMFIR.Entidades.ConceptoISR.Dto;

namespace UMFIR.Entidades.ConceptoISR
{ 
    [AbpAuthorize(PermissionNames.Pages_Users, PermissionNames.Pages_GrupoFinanzas, PermissionNames.Pages_ISR)]
    public class ConceptoISRAppService :
        AsyncCrudAppService<ConceptoISR, ConceptoISRDto, int, PagedConceptoISRResultRequestDto, ConceptoISRDto,
            ConceptoISRDto>, IConceptoISRAppService
    {
        private readonly IRepository<ConceptoISR, int> _conceptoISRRepository;
        private readonly IAbpSession _abpSession;
        private readonly LogInManager _logInManager;

        public ConceptoISRAppService(
            IRepository<ConceptoISR, int> conceptoISRsRepository,
            IAbpSession abpSession,
            LogInManager logInManager) : base(conceptoISRsRepository)
        {
            _conceptoISRRepository = conceptoISRsRepository;
            _abpSession = abpSession;
            _logInManager = logInManager;
        }

        public override async Task<ConceptoISRDto> CreateAsync(ConceptoISRDto input)
        {
            CheckCreatePermission();
            var conceptoISR = ObjectMapper.Map<ConceptoISR>(input);

            conceptoISR.MontoMinimo = input.MontoMinimo;
            conceptoISR.MontoMaximo = input.MontoMaximo;
            conceptoISR.Porcentaje = input.Porcentaje;
            conceptoISR.MontoFijo = input.MontoFijo;
            conceptoISR.FechaInicio = input.FechaInicio;
            conceptoISR.FechaVencimiento = input.FechaVencimiento;
            conceptoISR.VisibleVoucherEmpleado = input.VisibleVoucherEmpleado;
            conceptoISR.IsActive = input.IsActive;

            if (_abpSession.TenantId == null || _abpSession.TenantId.Value.Equals(null))
            {
                throw new EntityNotFoundException(typeof(ConceptoISR), input.Id);
            }

            conceptoISR.TenantId = _abpSession.TenantId.Value;
            conceptoISR.CreatedAt = DateTime.Now;
            conceptoISR.UpdatedAt = DateTime.Now;

            var result = await _conceptoISRRepository.InsertAsync(conceptoISR);

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(result);
        }

        public override async Task<ConceptoISRDto> UpdateAsync(ConceptoISRDto input)
        {
            CheckUpdatePermission();
            var ConceptoISR = await _conceptoISRRepository.GetAsync(input.Id);
            MapToEntity(input, ConceptoISR);

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(ConceptoISR);
        }

        public override Task<PagedResultDto<ConceptoISRDto>> GetAllAsync(PagedConceptoISRResultRequestDto input)
        {
            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }

            try
            {
                int id;
                var query = _conceptoISRRepository.GetAll()
                    .WhereIf(!input.Keyword.IsNullOrWhiteSpace(), x => (int.TryParse(input.Keyword, out id) && x.Id == id)
                    )
                    .WhereIf(_abpSession.TenantId != null, p => p.TenantId.Equals(_abpSession.TenantId))
                    .OrderByDescending(x => x.Id)
                    .ToList();

                List<ConceptoISR> lista = query
                    .Skip(input.SkipCount)
                    .Take(input.MaxResultCount)
                    .ToList();

                var result =
                    new PagedResultDto<ConceptoISRDto>(query.Count(), ObjectMapper.Map<List<ConceptoISRDto>>(lista));

                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<ConceptoISRDto>(0, new List<ConceptoISRDto>());
                return Task.FromResult(result);
            }
        }

        protected override void MapToEntity(ConceptoISRDto updateInput, ConceptoISR entity)
        {
            // Manually mapped since TenantDto contains non-editable properties too.
            entity.MontoMinimo = updateInput.MontoMinimo;
            entity.MontoMaximo = updateInput.MontoMaximo;
            entity.Porcentaje = updateInput.Porcentaje;
            entity.MontoFijo = updateInput.MontoFijo;
            entity.FechaInicio = updateInput.FechaInicio;
            entity.FechaVencimiento = updateInput.FechaVencimiento;
            entity.VisibleVoucherEmpleado = updateInput.VisibleVoucherEmpleado;
            entity.IsActive = updateInput.IsActive;

            if (_abpSession.TenantId == null || _abpSession.TenantId.Value.Equals(null))
            {
                throw new EntityNotFoundException(typeof(ConceptoISR), updateInput.Id);
            }

            entity.TenantId = _abpSession.TenantId.Value;
            entity.UpdatedAt = DateTime.Now;
        }

        public override async Task DeleteAsync(EntityDto<int> input)
        {
            CheckDeletePermission();
            var conceptoISR = await _conceptoISRRepository.GetAsync(input.Id);
            await _conceptoISRRepository.DeleteAsync(conceptoISR);
        }

        private void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }
    }
}