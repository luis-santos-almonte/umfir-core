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
using UMFIR.Authorization;
using UMFIR.Entidades.Empleado.Dto;

namespace UMFIR.Entidades.Empleado
{
    [AbpAuthorize]
    //[AbpAuthorize(PermissionNames.Pages_Empleados)]
    public class EmpleadoAppService : AsyncCrudAppService<Empleados, EmpleadoDto, int, PagedEmpleadoResultRequestDto, EmpleadoDto, EmpleadoDto>, IEmpleadoAppService
    {
        private readonly IRepository<Empleados, int> _empleadoRepository;
        private readonly IAbpSession _abpSession;
        private readonly LogInManager _logInManager;

        public EmpleadoAppService(
            IRepository<Empleados, int> empleadosRepository,
            IAbpSession abpSession,
            LogInManager logInManager) : base(empleadosRepository)
        {
            _empleadoRepository = empleadosRepository;
            _abpSession = abpSession;
            _logInManager = logInManager;
        }

        public override async Task<EmpleadoDto> CreateAsync(EmpleadoDto input)
        {
            CheckCreatePermission();
            var empleado = ObjectMapper.Map<Empleados>(input);

            empleado.Nombres = input.Nombres;
            empleado.Apellidos = input.Apellidos;
            empleado.Direccion = input.Direccion;
            empleado.Telefono = input.Telefono;
            empleado.Salario = input.Salario;
            empleado.RegularidadPago = input.RegularidadPago;
            empleado.DNI = input.DNI;
            empleado.FechaContratacion = input.FechaContratacion;
            empleado.IsActive = input.IsActive;

            if (_abpSession.TenantId == null || _abpSession.TenantId.Value.Equals(null))
            {
                throw new EntityNotFoundException(typeof(Empleados), input.Id);
            }

            empleado.TenantId = _abpSession.TenantId.Value;
            empleado.CreatedAt = DateTime.Now;
            empleado.UpdatedAt = DateTime.Now;

            var result = await _empleadoRepository.InsertAsync(empleado);

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(result);
        }

        public override async Task<EmpleadoDto> UpdateAsync(EmpleadoDto input)
        {
            CheckUpdatePermission();
            var Empleado = await _empleadoRepository.GetAsync(input.Id);
            MapToEntity(input, Empleado);

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(Empleado);
        }

        public override Task<PagedResultDto<EmpleadoDto>> GetAllAsync(PagedEmpleadoResultRequestDto input)
        {
            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }

            try
            {
                int id;
                var query = _empleadoRepository.GetAll()
                    .WhereIf(!input.Keyword.IsNullOrWhiteSpace(), x =>
                        x.Nombres.ToLower().Contains(input.Keyword.ToLower())
                        || x.Apellidos.ToLower().Contains(input.Keyword.ToLower())
                        || x.Telefono.ToLower().Contains(input.Keyword.ToLower())
                        || x.DNI.ToLower().Contains(input.Keyword.ToLower())
                        || (int.TryParse(input.Keyword, out id) && x.Id == id)
                    )
                    .WhereIf(_abpSession.TenantId != null, p => p.TenantId.Equals(_abpSession.TenantId))
                    .OrderByDescending(x => x.Id)
                    .ToList();

                List<Empleados> lista = query
                    .Skip(input.SkipCount)
                    .Take(input.MaxResultCount)
                    .ToList();

                var result =
                    new PagedResultDto<EmpleadoDto>(query.Count(), ObjectMapper.Map<List<EmpleadoDto>>(lista));

                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<EmpleadoDto>(0, new List<EmpleadoDto>());
                return Task.FromResult(result);
            }
        }

        protected override void MapToEntity(EmpleadoDto updateInput, Empleados entity)
        {
            // Manually mapped since TenantDto contains non-editable properties too.
            entity.Nombres = updateInput.Nombres;
            entity.Apellidos = updateInput.Apellidos;
            entity.Direccion = updateInput.Direccion;
            entity.Telefono = updateInput.Telefono;
            entity.Salario = updateInput.Salario;
            entity.RegularidadPago = updateInput.RegularidadPago;
            entity.DNI = updateInput.DNI;
            entity.FechaContratacion = updateInput.FechaContratacion;
            entity.IsActive = updateInput.IsActive;

            if (_abpSession.TenantId == null || _abpSession.TenantId.Value.Equals(null))
            {
                throw new EntityNotFoundException(typeof(Empleados), updateInput.Id);
            }

            entity.TenantId = _abpSession.TenantId.Value;
            entity.UpdatedAt = DateTime.Now;
        }

        public override async Task DeleteAsync(EntityDto<int> input)
        {
            CheckDeletePermission();
            var empleado = await _empleadoRepository.GetAsync(input.Id);
            await _empleadoRepository.DeleteAsync(empleado);
        }

        private void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }
    }
}
