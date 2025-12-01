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
using UMFIR.Entidades.ConceptoPrestamo.Dto;

namespace UMFIR.Entidades.ConceptoPrestamo
{ 
    [AbpAuthorize(PermissionNames.Pages_Users, PermissionNames.Pages_GrupoFinanzas, PermissionNames.Pages_Prestamos)]
    public class ConceptoPrestamoAppService :
       AsyncCrudAppService<ConceptoPrestamos, ConceptoPrestamoDto, int, PagedConceptoPrestamoResultRequestDto,
           ConceptoPrestamoDto, ConceptoPrestamoDto>, IConceptoPrestamoAppService
    {
        private readonly IRepository<ConceptoPrestamos, int> _conceptoPrestamoRepository;
        private readonly IAbpSession _abpSession;
        private readonly LogInManager _logInManager;

        public ConceptoPrestamoAppService(
            IRepository<ConceptoPrestamos, int> conceptoPrestamosRepository,
            IAbpSession abpSession,
            LogInManager logInManager) : base(conceptoPrestamosRepository)
        {
            _conceptoPrestamoRepository = conceptoPrestamosRepository;
            _abpSession = abpSession;
            _logInManager = logInManager;
        }

        public override async Task<ConceptoPrestamoDto> CreateAsync(ConceptoPrestamoDto input)
        {
            CheckCreatePermission();
            var conceptoPrestamo = ObjectMapper.Map<ConceptoPrestamos>(input);

            conceptoPrestamo.IDEmpleado = input.IDEmpleado;
            conceptoPrestamo.Descripcion = input.Descripcion;
            conceptoPrestamo.MontoPrestado = input.MontoPrestado;
            // Al crear el concepto el monto restante sera igual al monto 
            conceptoPrestamo.MontoRestante = input.MontoPrestado;
            conceptoPrestamo.MontoCuota = input.MontoCuota;
            conceptoPrestamo.PorcentajeCuota = input.PorcentajeCuota;
            conceptoPrestamo.EsFijo = input.EsFijo;
            conceptoPrestamo.VisibleVoucherEmpleado = input.VisibleVoucherEmpleado;
            conceptoPrestamo.DespuesImpuestos = input.DespuesImpuestos;
            conceptoPrestamo.IsActive = input.IsActive;

            if (_abpSession.TenantId == null || _abpSession.TenantId.Value.Equals(null))
            {
                throw new EntityNotFoundException(typeof(ConceptoPrestamos), input.Id);
            }

            conceptoPrestamo.TenantId = _abpSession.TenantId.Value;
            conceptoPrestamo.CreatedAt = DateTime.Now;
            conceptoPrestamo.UpdatedAt = DateTime.Now;

            var result = await _conceptoPrestamoRepository.InsertAsync(conceptoPrestamo);

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(result);
        }

        public override async Task<ConceptoPrestamoDto> UpdateAsync(ConceptoPrestamoDto input)
        {
            CheckUpdatePermission();
            var ConceptoPrestamo = await _conceptoPrestamoRepository.GetAsync(input.Id);
            MapToEntity(input, ConceptoPrestamo);

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(ConceptoPrestamo);
        }

        public override Task<PagedResultDto<ConceptoPrestamoDto>> GetAllAsync(PagedConceptoPrestamoResultRequestDto input)
        {
            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }

            try
            {
                int number;
                var query = _conceptoPrestamoRepository.GetAll()
                    .WhereIf(!input.Keyword.IsNullOrWhiteSpace(), x =>
                        x.Descripcion.ToLower().Contains(input.Keyword.ToLower())
                        || x.Empleado.Nombres.ToLower().Contains(input.Keyword.ToLower())
                        || x.Empleado.Apellidos.ToLower().Contains(input.Keyword.ToLower())
                        || x.Empleado.DNI.ToLower().Contains(input.Keyword.ToLower())
                        || (int.TryParse(input.Keyword, out number) && x.MontoPrestado == number)
                        || (int.TryParse(input.Keyword, out number) && x.Id == number)
                    )
                    .WhereIf(_abpSession.TenantId != null, p => p.TenantId.Equals(_abpSession.TenantId))
                    .OrderByDescending(x => x.Id)
                    .ToList();


                List<ConceptoPrestamos> lista = query
                    .Skip(input.SkipCount)
                    .Take(input.MaxResultCount)
                    .ToList();

                var result =
                    new PagedResultDto<ConceptoPrestamoDto>(query.Count(), ObjectMapper.Map<List<ConceptoPrestamoDto>>(lista));

                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<ConceptoPrestamoDto>(0, new List<ConceptoPrestamoDto>());
                return Task.FromResult(result);
            }
        }

        public Task<PagedResultDto<ConceptoPrestamoDto>> GetAllConceptos(PagedConceptoPrestamoResultRequestDto input, bool onlyFijos)
        {
            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }

            try
            {
                int number;
                var query = _conceptoPrestamoRepository.GetAll()
                    .WhereIf(!input.Keyword.IsNullOrWhiteSpace(), x =>
                        x.Descripcion.ToLower().Contains(input.Keyword.ToLower())
                        || x.Empleado.Nombres.ToLower().Contains(input.Keyword.ToLower())
                        || x.Empleado.Apellidos.ToLower().Contains(input.Keyword.ToLower())
                        || x.Empleado.DNI.ToLower().Contains(input.Keyword.ToLower())
                        || (int.TryParse(input.Keyword, out number) && x.MontoPrestado == number)
                        || (int.TryParse(input.Keyword, out number) && x.Id == number)
                    )
                    .WhereIf(_abpSession.TenantId != null, p => p.TenantId.Equals(_abpSession.TenantId))
                    .WhereIf(onlyFijos, x => x.EsFijo)
                    .WhereIf(!onlyFijos, x => !x.EsFijo)
                    .OrderByDescending(x => x.Id)
                    .ToList();


                List<ConceptoPrestamos> lista = query
                    .Skip(input.SkipCount)
                    .Take(input.MaxResultCount)
                    .ToList();

                var result =
                    new PagedResultDto<ConceptoPrestamoDto>(query.Count(), ObjectMapper.Map<List<ConceptoPrestamoDto>>(lista));

                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<ConceptoPrestamoDto>(0, new List<ConceptoPrestamoDto>());
                return Task.FromResult(result);
            }
        }

        public Task<PagedResultDto<ConceptoPrestamoDto>> GetPrestamosByEmpleado(int idEmpleado)
        {
            try
            {
                int number;
                var query = _conceptoPrestamoRepository.GetAll()
                    .Where(x => x.IDEmpleado.Equals(idEmpleado) && x.IsActive.Equals(true) && x.MontoRestante > 0)
                    .WhereIf(_abpSession.TenantId != null, p => p.TenantId.Equals(_abpSession.TenantId))
                    .OrderByDescending(x => x.Id)
                    .ToList();


                List<ConceptoPrestamos> lista = query
                    //.Skip(input.SkipCount)
                    //.Take(input.MaxResultCount)
                    .ToList();

                var result =
                    new PagedResultDto<ConceptoPrestamoDto>(query.Count(), ObjectMapper.Map<List<ConceptoPrestamoDto>>(lista));

                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<ConceptoPrestamoDto>(0, new List<ConceptoPrestamoDto>());
                return Task.FromResult(result);
            }
        }

        protected override void MapToEntity(ConceptoPrestamoDto updateInput, ConceptoPrestamos entity)
        {
            // Manually mapped since TenantDto contains non-editable properties too.
            entity.IDEmpleado = updateInput.IDEmpleado;
            entity.Descripcion = updateInput.Descripcion;
            entity.MontoPrestado = updateInput.MontoPrestado;
            entity.MontoRestante = updateInput.MontoRestante;
            entity.MontoCuota = updateInput.MontoCuota;
            entity.PorcentajeCuota = updateInput.PorcentajeCuota;
            entity.EsFijo = updateInput.EsFijo;
            entity.VisibleVoucherEmpleado = updateInput.VisibleVoucherEmpleado;
            entity.DespuesImpuestos = updateInput.DespuesImpuestos;
            entity.IsActive = updateInput.IsActive;
            entity.Inicio = updateInput.Inicio;
            entity.Fin = updateInput.Fin;

            if (_abpSession.TenantId == null || _abpSession.TenantId.Value.Equals(null))
            {
                throw new EntityNotFoundException(typeof(ConceptoPrestamos), updateInput.Id);
            }

            entity.TenantId = _abpSession.TenantId.Value;
            entity.UpdatedAt = DateTime.Now;
        }

        public override async Task DeleteAsync(EntityDto<int> input)
        {
            CheckDeletePermission();
            var conceptoPrestamo = await _conceptoPrestamoRepository.GetAsync(input.Id);
            await _conceptoPrestamoRepository.DeleteAsync(conceptoPrestamo);
        }

        private void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }
    }
}
