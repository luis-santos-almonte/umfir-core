using System;
using System.Collections.Generic;
using System.Linq;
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
using Microsoft.EntityFrameworkCore;
using UMFIR.Authorization;
using UMFIR.Entidades.ConceptoBeneficio;
using UMFIR.Entidades.ConceptoDeduccion;
using UMFIR.Entidades.ConceptoIngreso;
using UMFIR.Entidades.ConceptoPrestamo;
using UMFIR.Entidades.Empleado;
using UMFIR.Entidades.MovimientosNomina.Dto;
using UMFIR.Entidades.ResumenesNomina.Dto;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace UMFIR.Entidades.ResumenesNomina
{
    [AbpAuthorize]
    //[AbpAuthorize(PermissionNames.Pages_ResumenesNomina)]
    public class ResumenNominaAppService : AsyncCrudAppService<ResumenesNomina, ResumenNominaDto, int, PagedResumenNominaResultRequestDto, ResumenNominaDto, ResumenNominaDto>, IResumenNominaAppService
    {
        private readonly IRepository<ResumenesNomina, int> _resumenNominaRepository;
        private readonly IRepository<MovimientosNomina.MovimientosNomina, int> _movimientosNominaRepository;
        private readonly IRepository<Empleados, int> _empleadosRepository;
        private readonly IRepository<ConceptoIngresos, int> _conceptoIngresosRepository;
        private readonly IRepository<ConceptoDeducciones, int> _conceptoDeduccionesRepository;
        private readonly IRepository<ConceptoBeneficios, int> _conceptoBeneficiosRepository;
        private readonly IRepository<ConceptoPrestamos, int> _conceptoPrestamosRepository;
        private readonly IRepository<ConceptoISR.ConceptoISR, int> _conceptoISRRepository;
        private readonly IAbpSession _abpSession;
        private readonly LogInManager _logInManager;

        public ResumenNominaAppService(
            IRepository<ResumenesNomina, int> resumenesNominaRepository,
            IRepository<MovimientosNomina.MovimientosNomina, int> movimientosNominasRepository,
            IRepository<Empleados, int> empleadosRepository,
            IRepository<ConceptoIngresos, int> conceptoIngresosRepository,
            IRepository<ConceptoDeducciones, int> conceptoDeduccionesRepository,
            IRepository<ConceptoBeneficios, int> conceptoBeneficiosRepository,
            IRepository<ConceptoPrestamos, int> conceptoPrestamosRepository,
            IRepository<ConceptoISR.ConceptoISR, int> conceptoISRRepository,
            IAbpSession abpSession,
            LogInManager logInManager) : base(resumenesNominaRepository)
        {
            _resumenNominaRepository = resumenesNominaRepository;
            _movimientosNominaRepository = movimientosNominasRepository;
            _empleadosRepository = empleadosRepository;
            _conceptoIngresosRepository = conceptoIngresosRepository;
            _conceptoDeduccionesRepository = conceptoDeduccionesRepository;
            _conceptoBeneficiosRepository = conceptoBeneficiosRepository;
            _conceptoPrestamosRepository = conceptoPrestamosRepository;
            _conceptoISRRepository = conceptoISRRepository;
            _abpSession = abpSession;
            _logInManager = logInManager;
        }

        public override async Task<ResumenNominaDto> CreateAsync(ResumenNominaDto input)
        {
            CheckCreatePermission();
            var resumenNomina = ObjectMapper.Map<ResumenesNomina>(input);

            resumenNomina.IDEmpleado = input.IDEmpleado;
            resumenNomina.MontoIngresos = input.MontoIngresos;
            resumenNomina.MontoDeducciones = input.MontoDeducciones;
            resumenNomina.MontoBeneficios = input.MontoBeneficios;
            resumenNomina.MontoPrestamos = input.MontoPrestamos;
            resumenNomina.MontoISR = input.MontoISR;
            resumenNomina.Fecha = input.Fecha;
            resumenNomina.Estado = input.Estado;
            resumenNomina.IsActive = input.IsActive;

            if (_abpSession.TenantId == null || _abpSession.TenantId.Value.Equals(null))
            {
                throw new EntityNotFoundException(typeof(ResumenesNomina), input.Id);
            }

            resumenNomina.TenantId = _abpSession.TenantId.Value;
            resumenNomina.CreatedAt = DateTime.Now;
            resumenNomina.UpdatedAt = DateTime.Now;

            var result = await _resumenNominaRepository.InsertAsync(resumenNomina);

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(result);
        }

        public override async Task<ResumenNominaDto> UpdateAsync(ResumenNominaDto input)
        {
            CheckUpdatePermission();
            var ResumenNomina = await _resumenNominaRepository.GetAsync(input.Id);
            MapToEntity(input, ResumenNomina);

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(ResumenNomina);
        }

        public override Task<PagedResultDto<ResumenNominaDto>> GetAllAsync(PagedResumenNominaResultRequestDto input)
        {
            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }

            try
            {
                int id;
                var query = _resumenNominaRepository.GetAll()
                    .WhereIf(!input.Keyword.IsNullOrWhiteSpace(), x =>
                        x.Empleado.Nombres.ToLower().Contains(input.Keyword.ToLower())
                        || x.Empleado.Apellidos.ToLower().Contains(input.Keyword.ToLower())
                        || x.Empleado.Telefono.ToLower().Contains(input.Keyword.ToLower())
                        || x.Empleado.DNI.ToLower().Contains(input.Keyword.ToLower())
                        || (int.TryParse(input.Keyword, out id) && x.Id == id)
                    )
                    .WhereIf(_abpSession.TenantId != null, p => p.TenantId.Equals(_abpSession.TenantId))
                    .OrderByDescending(x => x.Id)
                    .ToList();

                List<ResumenesNomina> lista = query
                    .Skip(input.SkipCount)
                    .Take(input.MaxResultCount)
                    .ToList();

                var result =
                    new PagedResultDto<ResumenNominaDto>(query.Count(), ObjectMapper.Map<List<ResumenNominaDto>>(lista));

                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<ResumenNominaDto>(0, new List<ResumenNominaDto>());
                return Task.FromResult(result);
            }
        }

        public Task<PagedResultDto<ResumenNominaDto>> GetAllResumenesPendientes(PagedResumenNominaResultRequestDto input)
        {
            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }

            try
            {
                int id;

                var query = (from resumen in _resumenNominaRepository.GetAll()
                        join empleado in _empleadosRepository.GetAll() on resumen.IDEmpleado equals empleado.Id
                        where resumen.TenantId == _abpSession.TenantId && resumen.Estado == "Pendiente"
                        select new ResumenesNomina()
                        {
                            Id = resumen.Id,
                            IDEmpleado = resumen.IDEmpleado,
                            MontoIngresos = resumen.MontoIngresos,
                            MontoIngresosTSS = resumen.MontoIngresosTSS,
                            MontoDeducciones = resumen.MontoDeducciones,
                            MontoBeneficios = resumen.MontoBeneficios,
                            MontoISR = resumen.MontoISR,
                            MontoPrestamos = resumen.MontoPrestamos,
                            Fecha = resumen.Fecha,
                            Estado = resumen.Estado,
                            TenantId = resumen.TenantId,
                            IsActive = resumen.IsActive,
                            Empleado = empleado
                        }).WhereIf(!input.Keyword.IsNullOrWhiteSpace(),
                        x => (x.Empleado != null
                              && x.Empleado.Nombres.ToLower().Contains(input.Keyword.ToLower())) ||
                             x.Empleado.Apellidos.ToLower().Contains(input.Keyword.ToLower()) ||
                             x.Empleado.DNI.ToLower().Contains(input.Keyword.ToLower()) ||
                             x.Fecha.Date.ToString().Contains(input.Keyword)
                    )
                    .OrderByDescending(x => x.Id)
                    .ToList();

                List<ResumenesNomina> lista = query
                    .Skip(input.SkipCount)
                    .Take(input.MaxResultCount)
                    .ToList();

                var result =
                    new PagedResultDto<ResumenNominaDto>(query.Count(), ObjectMapper.Map<List<ResumenNominaDto>>(lista));

                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<ResumenNominaDto>(0, new List<ResumenNominaDto>());
                return Task.FromResult(result);
            }
        }

        public Task<PagedResultDto<ResumenNominaDto>> GetAllByEmpleado(PagedResumenNominaResultRequestDto input)
        {
            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }

            try
            {
                var query = _resumenNominaRepository.GetAll()
                    .Where(x=>x.IDEmpleado.Equals(int.Parse(input.Keyword)))
                    .WhereIf(_abpSession.TenantId != null, p => p.TenantId.Equals(_abpSession.TenantId))
                    .ToList();

                List<ResumenesNomina> lista = query
                    .Skip(input.SkipCount)
                    .Take(input.MaxResultCount)
                    .OrderByDescending(x => x.Id)
                    .ToList();

                var result =
                    new PagedResultDto<ResumenNominaDto>(query.Count(), ObjectMapper.Map<List<ResumenNominaDto>>(lista));

                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<ResumenNominaDto>(0, new List<ResumenNominaDto>());
                return Task.FromResult(result);
            }
        }

        public Task<PagedResultDto<ResumenNominaDto>> GetResumenesPendientesPorEmpleado(int idEmpleado)
        {
            //if (input.Keyword == null || input.Keyword == "null")
            //{
            //    input.Keyword = "";
            //}

            try
            {
                int id;
                var query = _resumenNominaRepository.GetAll()
                    .Where(x => x.IDEmpleado.Equals(idEmpleado) && x.Estado.Equals("Pendiente"))
                    .WhereIf(_abpSession.TenantId != null, p => p.TenantId.Equals(_abpSession.TenantId))
                    .OrderByDescending(x => x.Id)
                    .ToList();

                List<ResumenesNomina> lista = query
                    //.Skip(input.SkipCount)
                    //.Take(input.MaxResultCount)
                    .ToList();

                var result =
                    new PagedResultDto<ResumenNominaDto>(query.Count(), ObjectMapper.Map<List<ResumenNominaDto>>(lista));

                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<ResumenNominaDto>(0, new List<ResumenNominaDto>());
                return Task.FromResult(result);
            }
        }

        public Task<PagedResultDto<ResumenNominaDto>> GetResumenesPorFecha(PagedResumenNominaResultRequestDto input)
        {
            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }

            try
            {
                int id;
                var query = _resumenNominaRepository.GetAll()
                    .Where(x => x.IsActive)
                    .WhereIf(!string.IsNullOrEmpty(input.Keyword),
                        x => x.Fecha.ToString().ToLower().Contains(input.Keyword))
                    .WhereIf(_abpSession.TenantId != null, p => p.TenantId.Equals(_abpSession.TenantId))
                    .OrderByDescending(x => x.Fecha)
                    .ToList();

                List<ResumenesNomina> lista = query
                    .Skip(input.SkipCount)
                    .Take(input.MaxResultCount)
                    .ToList();

                var result =
                    new PagedResultDto<ResumenNominaDto>(query.Count(), ObjectMapper.Map<List<ResumenNominaDto>>(lista));

                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<ResumenNominaDto>(0, new List<ResumenNominaDto>());
                return Task.FromResult(result);
            }
        }

        protected override void MapToEntity(ResumenNominaDto updateInput, ResumenesNomina entity)
        {
            // Manually mapped since TenantDto contains non-editable properties too.
            entity.IDEmpleado = updateInput.IDEmpleado;
            entity.MontoIngresos = updateInput.MontoIngresos;
            entity.MontoDeducciones = updateInput.MontoDeducciones;
            entity.MontoBeneficios = updateInput.MontoBeneficios;
            entity.MontoPrestamos = updateInput.MontoPrestamos;
            entity.MontoISR = updateInput.MontoISR;
            entity.Fecha = updateInput.Fecha;
            entity.Estado = updateInput.Estado;
            entity.IsActive = updateInput.IsActive;

            if (_abpSession.TenantId == null || _abpSession.TenantId.Value.Equals(null))
            {
                throw new EntityNotFoundException(typeof(ResumenesNomina), updateInput.Id);
            }

            entity.TenantId = _abpSession.TenantId.Value;
            entity.UpdatedAt = DateTime.Now;
        }

        public override async Task DeleteAsync(EntityDto<int> input)
        {
            CheckDeletePermission();
            var resumenNomina = await _resumenNominaRepository.GetAsync(input.Id);
            await _resumenNominaRepository.DeleteAsync(resumenNomina);
        }

        private void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }
    }
}
