using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Threading.Tasks;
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
using UMFIR.Authorization;
using UMFIR.Entidades.ConceptoBeneficio;
using UMFIR.Entidades.ConceptoDeduccion.Dto;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace UMFIR.Entidades.ConceptoDeduccion
{
    [AbpAuthorize]
    //[AbpAuthorize(PermissionNames.Pages_Deducciones)]
    public class ConceptoDeduccionAppService : AsyncCrudAppService<ConceptoDeducciones, ConceptoDeduccionDto, int, PagedConceptoDeduccionResultRequestDto, ConceptoDeduccionDto, ConceptoDeduccionDto>, IConceptoDeduccionAppService
    {
        private readonly IRepository<ConceptoDeducciones> _conceptoDeduccionRepository;
        private readonly IAbpSession _abpSession;
        private readonly LogInManager _logInManager;

        public ConceptoDeduccionAppService(
            IRepository<ConceptoDeducciones, int> conceptoDeduccionRepository,
            IRepository<ConceptoDeducciones> conceptoDeduccionesRepository,
            IAbpSession abpSession,
            LogInManager logInManager) : base(conceptoDeduccionRepository)
        {
            _conceptoDeduccionRepository = conceptoDeduccionesRepository;
            _abpSession = abpSession;
            _logInManager = logInManager;
        }

        public override async Task<ConceptoDeduccionDto> CreateAsync(ConceptoDeduccionDto input)
        {
            CheckCreatePermission();
            ConceptoDeducciones conceptoDeduccion = ObjectMapper.Map<ConceptoDeducciones>(input);

            conceptoDeduccion.Descripcion = input.Descripcion;
            conceptoDeduccion.Monto = input.Monto;
            conceptoDeduccion.Porcentaje = input.Porcentaje;
            conceptoDeduccion.EsFijo = input.EsFijo;
            conceptoDeduccion.VisibleVoucherEmpleado = input.VisibleVoucherEmpleado;
            conceptoDeduccion.DespuesImpuestos = input.DespuesImpuestos;
            conceptoDeduccion.IsActive = input.IsActive;
            conceptoDeduccion.Inicio = input.Inicio;
            conceptoDeduccion.Fin = input.Fin;

            if (_abpSession.TenantId == null || _abpSession.TenantId.Value.Equals(null))
            {
                throw new EntityNotFoundException(typeof(ConceptoDeducciones), input.Id);
            }

            conceptoDeduccion.TenantId = _abpSession.TenantId.Value;
            conceptoDeduccion.CreatedAt = DateTime.Now;
            conceptoDeduccion.UpdatedAt = DateTime.Now;


            var result = await _conceptoDeduccionRepository.InsertAsync(conceptoDeduccion);
            
            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(result);
        }

        public override async Task<ConceptoDeduccionDto> UpdateAsync(ConceptoDeduccionDto input)
        {
            CheckUpdatePermission();

            var conceptoDeduccion = await _conceptoDeduccionRepository.GetAsync(input.Id);
            MapToEntity(input, conceptoDeduccion);
            
            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(conceptoDeduccion);
        }

        public override Task<PagedResultDto<ConceptoDeduccionDto>> GetAllAsync(PagedConceptoDeduccionResultRequestDto input)
        {
            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }
            try
            {
                int number;
                var query = _conceptoDeduccionRepository.GetAll()
                    .WhereIf(!input.Keyword.IsNullOrWhiteSpace(), x =>
                    x.Descripcion.ToLower().Contains(input.Keyword.ToLower())
                    || (int.TryParse(input.Keyword, out number) && x.Monto == number)
                    || (int.TryParse(input.Keyword, out number) && x.Porcentaje == number)
                    || (int.TryParse(input.Keyword, out number) && x.Id == number)
                )
                    .WhereIf(_abpSession.TenantId != null, p => p.TenantId.Equals(_abpSession.TenantId))
                    .OrderByDescending(x=>x.Id)
                    .ToList();

                // query = FilterHelper<Paciente>.FilerByProperties(input.Keyword, query);
                List<ConceptoDeducciones> lista = query
                    .Skip(input.SkipCount)
                    .Take(input.MaxResultCount)
                    .ToList();


                var result = new PagedResultDto<ConceptoDeduccionDto>(query.Count(), ObjectMapper.Map<List<ConceptoDeduccionDto>>(lista));
                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<ConceptoDeduccionDto>(0, new List<ConceptoDeduccionDto>());
                return Task.FromResult(result);
            }
        }

        public Task<PagedResultDto<ConceptoDeduccionDto>> GetAllConceptos(PagedConceptoDeduccionResultRequestDto input, bool onlyFijos)
        {
            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }
            try
            {
                int number;
                var query = _conceptoDeduccionRepository.GetAll()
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

                // query = FilterHelper<Paciente>.FilerByProperties(input.Keyword, query);
                List<ConceptoDeducciones> lista = query
                    .Skip(input.SkipCount)
                    .Take(input.MaxResultCount)
                    .ToList();


                var result = new PagedResultDto<ConceptoDeduccionDto>(query.Count(), ObjectMapper.Map<List<ConceptoDeduccionDto>>(lista));
                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<ConceptoDeduccionDto>(0, new List<ConceptoDeduccionDto>());
                return Task.FromResult(result);
            }
        }

        protected override void MapToEntity(ConceptoDeduccionDto updateInput, ConceptoDeducciones entity)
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
                throw new EntityNotFoundException(typeof(ConceptoDeducciones), updateInput.Id);
            }

            entity.TenantId = _abpSession.TenantId.Value;
            entity.UpdatedAt = DateTime.Now;


            //if (updateInput.ListaHistClinicaActuals.Count()> 0) { 
            //entity.ListaHistClinicaActuals = updateInput.ListaHistClinicaActuals;
            //}
        }

        public override async Task DeleteAsync(EntityDto<int> input)
        {
            CheckDeletePermission();
            var conceptoDeduccion = await _conceptoDeduccionRepository.GetAsync(input.Id);
            await _conceptoDeduccionRepository.DeleteAsync(conceptoDeduccion);
        }

        private void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }
    }
}
